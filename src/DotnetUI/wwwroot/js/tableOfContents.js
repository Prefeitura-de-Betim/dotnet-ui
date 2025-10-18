let observer = null;
let dotNetRef = null;

export function initTableOfContents(dotNetReference) {
    dotNetRef = dotNetReference;

    // Clean up existing observer
    if (observer) {
        observer.disconnect();
    }

    // Get all headings with IDs
    const headings = document.querySelectorAll('h2[id], h3[id]');

    if (headings.length === 0) return;

    // Create intersection observer
    observer = new IntersectionObserver(
        (entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    dotNetRef.invokeMethodAsync('UpdateActiveSection', entry.target.id);
                }
            });
        },
        {
            rootMargin: '-80px 0px -80% 0px',
            threshold: 1.0
        }
    );

    // Observe all headings
    headings.forEach((heading) => {
        observer.observe(heading);
    });
}

export function scrollToSection(id) {
    const element = document.getElementById(id);
    if (element) {
        const yOffset = -80; // Offset for sticky header
        const y = element.getBoundingClientRect().top + window.pageYOffset + yOffset;

        window.scrollTo({
            top: y,
            behavior: 'smooth'
        });
    }
}

export function dispose() {
    if (observer) {
        observer.disconnect();
        observer = null;
    }
    dotNetRef = null;
}
