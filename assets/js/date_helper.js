function formatDate(date, format = 'yyyyMMdd') {
    // Get the year, month, and day from the date object
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0'); // Months are 0-based, add 1 to make it 1-based
    const day = String(date.getDate()).padStart(2, '0');
    const monthNames = ["January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"];
    const monthName = monthNames[date.getMonth()]; // Use getMonth() to get month name from array
    // Format the date string in "YYYY-MM-DD" format
    switch (format) {
        case 'yyyyMMdd':
            return `${year}${month}${day}`;
        case 'MM/dd/yyyy':
            return `${month}/${day}/${year}`;
        case 'MMMM dd, yyyy':
            return `${monthName} ${day}, ${year}`;
        case 'dd MMMM yyyy':
            return `${day} ${monthName} ${year}`;
        default:
            return `${year}-${month}-${day}`;
    }
}