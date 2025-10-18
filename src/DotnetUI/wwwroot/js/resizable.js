// Resizable panel drag functionality
export function initializeResizable() {
    const handles = document.querySelectorAll('[data-panel-resize-handle-enabled="true"]');

    handles.forEach(handle => {
        // Prevent duplicate event listeners
        if (handle.dataset.initialized === 'true') {
            return;
        }
        handle.dataset.initialized = 'true';

        handle.addEventListener('mousedown', (e) => {
            e.preventDefault();

            // Find the resizable container and get direction
            const container = handle.closest('.flex');
            if (!container) return;

            const isVertical = container.classList.contains('flex-col');

            // Find previous and next panels
            let currentElement = handle;
            let prevPanel = null;
            let nextPanel = null;

            // Find previous panel
            while (currentElement.previousElementSibling) {
                currentElement = currentElement.previousElementSibling;
                if (currentElement.classList.contains('relative')) {
                    prevPanel = currentElement;
                    break;
                }
            }

            // Reset to handle and find next panel
            currentElement = handle;
            while (currentElement.nextElementSibling) {
                currentElement = currentElement.nextElementSibling;
                if (currentElement.classList.contains('relative')) {
                    nextPanel = currentElement;
                    break;
                }
            }

            if (!prevPanel || !nextPanel) return;

            const containerRect = container.getBoundingClientRect();
            const startPos = isVertical ? e.clientY : e.clientX;
            const containerSize = isVertical ? containerRect.height : containerRect.width;

            // Get current sizes
            const prevSize = isVertical ? prevPanel.offsetHeight : prevPanel.offsetWidth;
            const nextSize = isVertical ? nextPanel.offsetHeight : nextPanel.offsetWidth;

            const onMouseMove = (moveEvent) => {
                const currentPos = isVertical ? moveEvent.clientY : moveEvent.clientX;
                const delta = currentPos - startPos;
                const deltaPercent = (delta / containerSize) * 100;

                // Calculate new sizes
                const prevPercent = (prevSize / containerSize) * 100;
                const nextPercent = (nextSize / containerSize) * 100;

                let newPrevPercent = prevPercent + deltaPercent;
                let newNextPercent = nextPercent - deltaPercent;

                // Apply min/max constraints (minimum 10%, maximum 90%)
                const minPercent = 10;
                const maxPercent = 90;

                if (newPrevPercent < minPercent) {
                    newPrevPercent = minPercent;
                    newNextPercent = 100 - newPrevPercent;
                } else if (newPrevPercent > maxPercent) {
                    newPrevPercent = maxPercent;
                    newNextPercent = 100 - newPrevPercent;
                }

                if (newNextPercent < minPercent) {
                    newNextPercent = minPercent;
                    newPrevPercent = 100 - newNextPercent;
                } else if (newNextPercent > maxPercent) {
                    newNextPercent = maxPercent;
                    newPrevPercent = 100 - newNextPercent;
                }

                // Update panel sizes
                if (isVertical) {
                    prevPanel.style.height = `${newPrevPercent}%`;
                    nextPanel.style.height = `${newNextPercent}%`;
                } else {
                    prevPanel.style.width = `${newPrevPercent}%`;
                    nextPanel.style.width = `${newNextPercent}%`;
                }
            };

            const onMouseUp = () => {
                document.removeEventListener('mousemove', onMouseMove);
                document.removeEventListener('mouseup', onMouseUp);
                document.body.style.cursor = '';
                document.body.style.userSelect = '';
            };

            document.addEventListener('mousemove', onMouseMove);
            document.addEventListener('mouseup', onMouseUp);
            document.body.style.cursor = isVertical ? 'row-resize' : 'col-resize';
            document.body.style.userSelect = 'none';
        });

        // Add hover cursor
        handle.addEventListener('mouseenter', () => {
            const container = handle.closest('.flex');
            const isVertical = container?.classList.contains('flex-col');
            handle.style.cursor = isVertical ? 'row-resize' : 'col-resize';
        });
    });
}

// Auto-initialize on page load and re-initialize on updates
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initializeResizable);
} else {
    initializeResizable();
}

// Export for manual initialization (e.g., after Blazor renders new content)
export function reinitialize() {
    initializeResizable();
}
