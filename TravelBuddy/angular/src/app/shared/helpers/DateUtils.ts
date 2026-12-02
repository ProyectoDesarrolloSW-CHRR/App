const MONTHS = [
    'Jan.', 'Feb.', 'Mar.', 'Apr.', 'May.', 'Jun.',
    'Jul.', 'Aug.', 'Sep.', 'Oct.', 'Nov.', 'Dec.'
];

export class DateUtils {
    static formatDate(value: string | Date | null | undefined): string {
        if (!value) {
            return '';
        }
    
        const date = value instanceof Date ? value : new Date(value);
    
        if (Number.isNaN(date.getTime())) {
            return '';
        }
    
        const now = new Date();
        const elapsed = now.getTime() - date.getTime();
    
        if (elapsed >= 0 && elapsed < 24 * 60 * 60 * 1000) {
            return new Intl.DateTimeFormat('en-GB', {
                hour: '2-digit',
                minute: '2-digit',
                hour12: false
            }).format(date);
        }
    
        if (elapsed >= 24 * 60 * 60 * 1000 &&
            elapsed < 7 * 24 * 60 * 60 * 1000) {
            const days = Math.floor(elapsed / (24 * 60 * 60 * 1000));
            return `${days} ${days === 1 ? 'day' : 'days'} ago`;
        }
    
        const month = MONTHS[date.getMonth()];
        const day = date.getDate();
    
        if (date.getFullYear() !== now.getFullYear()) {
            return `${month} ${day} of ${date.getFullYear()}`;
        }
    
        return `${month} ${day}`;
    }
}
