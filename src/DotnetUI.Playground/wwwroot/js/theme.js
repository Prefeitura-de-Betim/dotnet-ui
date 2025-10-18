// Theme management with localStorage persistence
export function getTheme() {
    return localStorage.getItem('theme') || 'dark';
}

export function setTheme(theme) {
    localStorage.setItem('theme', theme);
}

export function initTheme() {
    const theme = getTheme();
    document.documentElement.classList.toggle('dark', theme === 'dark');
    document.documentElement.classList.toggle('light', theme === 'light');
    return theme;
}
