/**
 * Click outside detection utility for DotnetUI components
 */

export function addClickOutsideListener(dotNetHelper, elementRef, excludeElementRef) {
    let isFirstClick = true;

    const handleClickOutside = async (event) => {
        // Skip if element doesn't exist
        if (!elementRef) {
            return;
        }

        // Check if click is outside the element
        const isOutside = !elementRef.contains(event.target);

        // Check if click is not on excluded element (e.g., trigger button)
        const isNotExcluded = !excludeElementRef || !excludeElementRef.contains(event.target);

        if (isOutside && isNotExcluded) {
            // Close immediately on first click outside
            await dotNetHelper.invokeMethodAsync('NotifyClickOutside');
        }
    };

    // Use capture phase to ensure we catch the event before other handlers
    document.addEventListener('click', handleClickOutside, true);
    document.addEventListener('contextmenu', handleClickOutside, true);

    // Return cleanup function
    return {
        remove: () => {
            document.removeEventListener('click', handleClickOutside, true);
            document.removeEventListener('contextmenu', handleClickOutside, true);
        }
    };
}
