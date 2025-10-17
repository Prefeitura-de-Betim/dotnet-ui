# DotnetUI Makefile
# Automation commands for building, running, and publishing the DotnetUI library

.PHONY: help install build clean test preview dev publish restore format lint check-deps

# Default target
.DEFAULT_GOAL := help

## Colors for output
COLOR_RESET   = \033[0m
COLOR_INFO    = \033[36m
COLOR_SUCCESS = \033[32m
COLOR_WARNING = \033[33m
COLOR_ERROR   = \033[31m

# Project paths
LIBRARY_PATH = src/DotnetUI
PLAYGROUND_PATH = src/DotnetUI.Playground
SOLUTION_FILE = DotnetUI.slnx

# Build configuration
BUILD_CONFIG ?= Debug
RUNTIME ?= linux-x64

##@ Help

help: ## Display this help message
	@echo "$(COLOR_INFO)DotnetUI - Makefile Commands$(COLOR_RESET)"
	@echo ""
	@awk 'BEGIN {FS = ":.*##"; printf "\nUsage:\n  make $(COLOR_SUCCESS)<target>$(COLOR_RESET)\n"} /^[a-zA-Z_-]+:.*?##/ { printf "  $(COLOR_SUCCESS)%-15s$(COLOR_RESET) %s\n", $$1, $$2 } /^##@/ { printf "\n$(COLOR_INFO)%s$(COLOR_RESET)\n", substr($$0, 5) } ' $(MAKEFILE_LIST)

##@ Development

install: ## Install dependencies and restore packages
	@echo "$(COLOR_INFO)📦 Installing dependencies...$(COLOR_RESET)"
	@cd $(PLAYGROUND_PATH) && npm install
	@dotnet restore
	@echo "$(COLOR_SUCCESS)✅ Dependencies installed!$(COLOR_RESET)"

restore: ## Restore NuGet packages
	@echo "$(COLOR_INFO)📦 Restoring NuGet packages...$(COLOR_RESET)"
	@dotnet restore
	@echo "$(COLOR_SUCCESS)✅ Packages restored!$(COLOR_RESET)"

dev: install ## Run development server with hot reload
	@echo "$(COLOR_INFO)🚀 Starting development server...$(COLOR_RESET)"
	@echo "$(COLOR_WARNING)📍 Server will be available at: http://localhost:5000$(COLOR_RESET)"
	@cd $(PLAYGROUND_PATH) && dotnet watch run

preview: install ## Run preview server (optimized build)
	@echo "$(COLOR_INFO)🔍 Starting preview server...$(COLOR_RESET)"
	@echo "$(COLOR_WARNING)📍 Server will be available at: http://localhost:5000$(COLOR_RESET)"
	@dotnet run --project $(PLAYGROUND_PATH)/DotnetUI.Playground.csproj --configuration Release

##@ Building

build: ## Build the library and playground
	@echo "$(COLOR_INFO)🔨 Building DotnetUI library...$(COLOR_RESET)"
	@dotnet build $(LIBRARY_PATH)/DotnetUI.csproj --configuration $(BUILD_CONFIG)
	@echo "$(COLOR_SUCCESS)✅ Library built successfully!$(COLOR_RESET)"

build-release: ## Build in Release mode
	@echo "$(COLOR_INFO)🔨 Building DotnetUI in Release mode...$(COLOR_RESET)"
	@dotnet build $(LIBRARY_PATH)/DotnetUI.csproj --configuration Release
	@echo "$(COLOR_SUCCESS)✅ Release build completed!$(COLOR_RESET)"

build-playground: ## Build only the playground application
	@echo "$(COLOR_INFO)🎮 Building playground...$(COLOR_RESET)"
	@dotnet build $(PLAYGROUND_PATH)/DotnetUI.Playground.csproj --configuration $(BUILD_CONFIG)
	@echo "$(COLOR_SUCCESS)✅ Playground built successfully!$(COLOR_RESET)"

build-all: clean restore ## Clean, restore, and build everything
	@echo "$(COLOR_INFO)🏗️  Building entire solution...$(COLOR_RESET)"
	@dotnet build --configuration $(BUILD_CONFIG)
	@echo "$(COLOR_SUCCESS)✅ Full build completed!$(COLOR_RESET)"

##@ Publishing

pack: build-release ## Create NuGet package
	@echo "$(COLOR_INFO)📦 Creating NuGet package...$(COLOR_RESET)"
	@dotnet pack $(LIBRARY_PATH)/DotnetUI.csproj --configuration Release --output ./nupkg
	@echo "$(COLOR_SUCCESS)✅ NuGet package created in ./nupkg/$(COLOR_RESET)"

publish: pack ## Build and publish to NuGet (requires API key)
	@echo "$(COLOR_INFO)🚀 Publishing to NuGet...$(COLOR_RESET)"
	@if [ -z "$$NUGET_API_KEY" ]; then \
		echo "$(COLOR_ERROR)❌ Error: NUGET_API_KEY environment variable not set!$(COLOR_RESET)"; \
		exit 1; \
	fi
	@dotnet nuget push ./nupkg/*.nupkg --api-key $$NUGET_API_KEY --source https://api.nuget.org/v3/index.json
	@echo "$(COLOR_SUCCESS)✅ Published to NuGet!$(COLOR_RESET)"

publish-local: pack ## Publish to local NuGet feed
	@echo "$(COLOR_INFO)📦 Publishing to local NuGet feed...$(COLOR_RESET)"
	@dotnet nuget push ./nupkg/*.nupkg --source ~/.nuget/local-packages
	@echo "$(COLOR_SUCCESS)✅ Published to local feed!$(COLOR_RESET)"

publish-playground: ## Publish playground to production
	@echo "$(COLOR_INFO)🚀 Publishing playground...$(COLOR_RESET)"
	@dotnet publish $(PLAYGROUND_PATH)/DotnetUI.Playground.csproj \
		--configuration Release \
		--output ./publish/playground
	@echo "$(COLOR_SUCCESS)✅ Playground published to ./publish/playground/$(COLOR_RESET)"

##@ Testing & Quality

test: ## Run all tests
	@echo "$(COLOR_INFO)🧪 Running tests...$(COLOR_RESET)"
	@dotnet test --configuration $(BUILD_CONFIG)
	@echo "$(COLOR_SUCCESS)✅ Tests completed!$(COLOR_RESET)"

test-watch: ## Run tests in watch mode
	@echo "$(COLOR_INFO)👀 Running tests in watch mode...$(COLOR_RESET)"
	@dotnet watch test

format: ## Format code using dotnet format
	@echo "$(COLOR_INFO)✨ Formatting code...$(COLOR_RESET)"
	@dotnet format
	@echo "$(COLOR_SUCCESS)✅ Code formatted!$(COLOR_RESET)"

lint: ## Check code style and formatting
	@echo "$(COLOR_INFO)🔍 Checking code style...$(COLOR_RESET)"
	@dotnet format --verify-no-changes
	@echo "$(COLOR_SUCCESS)✅ Code style is good!$(COLOR_RESET)"

check: lint test ## Run linting and tests
	@echo "$(COLOR_SUCCESS)✅ All checks passed!$(COLOR_RESET)"

##@ Maintenance

clean: ## Clean build artifacts
	@echo "$(COLOR_INFO)🧹 Cleaning build artifacts...$(COLOR_RESET)"
	@dotnet clean
	@rm -rf $(LIBRARY_PATH)/bin $(LIBRARY_PATH)/obj
	@rm -rf $(PLAYGROUND_PATH)/bin $(PLAYGROUND_PATH)/obj
	@rm -rf ./nupkg ./publish
	@echo "$(COLOR_SUCCESS)✅ Cleaned!$(COLOR_RESET)"

clean-all: clean ## Clean everything including dependencies
	@echo "$(COLOR_INFO)🧹 Deep cleaning...$(COLOR_RESET)"
	@rm -rf $(PLAYGROUND_PATH)/node_modules
	@rm -rf $(PLAYGROUND_PATH)/package-lock.json
	@find . -name "bin" -type d -exec rm -rf {} + 2>/dev/null || true
	@find . -name "obj" -type d -exec rm -rf {} + 2>/dev/null || true
	@echo "$(COLOR_SUCCESS)✅ Deep clean completed!$(COLOR_RESET)"

rebuild: clean-all install build ## Full rebuild from scratch
	@echo "$(COLOR_SUCCESS)✅ Rebuild completed!$(COLOR_RESET)"

##@ Utilities

watch-css: ## Watch and rebuild Tailwind CSS
	@echo "$(COLOR_INFO)👀 Watching Tailwind CSS...$(COLOR_RESET)"
	@cd $(PLAYGROUND_PATH) && npx tailwindcss -i ./wwwroot/css/app.css -o ./wwwroot/css/app.min.css --watch

build-css: ## Build Tailwind CSS
	@echo "$(COLOR_INFO)🎨 Building Tailwind CSS...$(COLOR_RESET)"
	@cd $(PLAYGROUND_PATH) && npx tailwindcss -i ./wwwroot/css/app.css -o ./wwwroot/css/app.min.css --minify
	@echo "$(COLOR_SUCCESS)✅ CSS built!$(COLOR_RESET)"

check-deps: ## Check for outdated dependencies
	@echo "$(COLOR_INFO)🔍 Checking dependencies...$(COLOR_RESET)"
	@dotnet list package --outdated
	@echo "$(COLOR_INFO)NPM packages:$(COLOR_RESET)"
	@cd $(PLAYGROUND_PATH) && npm outdated || true

update-deps: ## Update all dependencies
	@echo "$(COLOR_INFO)⬆️  Updating dependencies...$(COLOR_RESET)"
	@dotnet restore
	@cd $(PLAYGROUND_PATH) && npm update
	@echo "$(COLOR_SUCCESS)✅ Dependencies updated!$(COLOR_RESET)"

stats: ## Show project statistics
	@echo "$(COLOR_INFO)📊 Project Statistics$(COLOR_RESET)"
	@echo ""
	@echo "$(COLOR_SUCCESS)Components:$(COLOR_RESET)"
	@find $(LIBRARY_PATH)/Components -name "*.razor" | wc -l | xargs echo "  .razor files:"
	@find $(LIBRARY_PATH)/Components -type d -mindepth 1 -maxdepth 1 | wc -l | xargs echo "  Component directories:"
	@echo ""
	@echo "$(COLOR_SUCCESS)Code Statistics:$(COLOR_RESET)"
	@find $(LIBRARY_PATH) -name "*.cs" | xargs wc -l | tail -1 | awk '{print "  C# lines: " $$1}'
	@find $(LIBRARY_PATH) -name "*.razor" | xargs wc -l | tail -1 | awk '{print "  Razor lines: " $$1}'
	@echo ""
	@echo "$(COLOR_SUCCESS)Build Information:$(COLOR_RESET)"
	@dotnet --version | xargs echo "  .NET SDK:"
	@echo "  Build Config: $(BUILD_CONFIG)"

info: ## Show project information
	@echo "$(COLOR_INFO)📋 DotnetUI Project Information$(COLOR_RESET)"
	@echo ""
	@echo "$(COLOR_SUCCESS)Project:$(COLOR_RESET)      DotnetUI - shadcn/ui for Blazor"
	@echo "$(COLOR_SUCCESS)Version:$(COLOR_RESET)      1.0.0"
	@echo "$(COLOR_SUCCESS)Framework:$(COLOR_RESET)    .NET 9.0"
	@echo "$(COLOR_SUCCESS)License:$(COLOR_RESET)      MIT"
	@echo ""
	@echo "$(COLOR_SUCCESS)Paths:$(COLOR_RESET)"
	@echo "  Library:    $(LIBRARY_PATH)"
	@echo "  Playground: $(PLAYGROUND_PATH)"
	@echo "  Solution:   $(SOLUTION_FILE)"
	@echo ""
	@echo "$(COLOR_SUCCESS)URLs:$(COLOR_RESET)"
	@echo "  Development: http://localhost:5000"
	@echo "  HTTPS:       https://localhost:5001"

##@ Git & Version Control

git-clean: ## Clean git-ignored files (be careful!)
	@echo "$(COLOR_WARNING)⚠️  This will remove all git-ignored files!$(COLOR_RESET)"
	@read -p "Are you sure? [y/N] " -n 1 -r; \
	echo; \
	if [[ $$REPLY =~ ^[Yy]$$ ]]; then \
		git clean -fdX; \
		echo "$(COLOR_SUCCESS)✅ Git-ignored files removed!$(COLOR_RESET)"; \
	else \
		echo "$(COLOR_INFO)Cancelled.$(COLOR_RESET)"; \
	fi

##@ Docker (Future)

docker-build: ## Build Docker image (placeholder)
	@echo "$(COLOR_WARNING)🐳 Docker support coming soon!$(COLOR_RESET)"

docker-run: ## Run Docker container (placeholder)
	@echo "$(COLOR_WARNING)🐳 Docker support coming soon!$(COLOR_RESET)"

##@ Quick Commands

quick-check: build lint ## Quick build and lint check
	@echo "$(COLOR_SUCCESS)✅ Quick check passed!$(COLOR_RESET)"

quick-test: build test ## Quick build and test
	@echo "$(COLOR_SUCCESS)✅ Quick test passed!$(COLOR_RESET)"
