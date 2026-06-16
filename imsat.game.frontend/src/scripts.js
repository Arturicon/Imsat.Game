export function formatDateToReadable(isoString) {
    // Parse the ISO string into a Date object
    const date = new Date(isoString);

    // Check if the date is valid
    if (isNaN(date.getTime())) {
        return "Invalid date";
    }

    // Options for formatting the date
    const options = {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit',
        timeZoneName: 'short'
    };

    // Format the date to a readable string
    const formattedDate = date.toLocaleString('en-US', options);

    return formattedDate;
}


export function getAccessToken(auth) {
    if (auth) return 'Bearer ' + auth.user.access_token;
    return "adminToken";
}

export function translatePhase(phase) {
    switch (phase.toLowerCase()) {
        case 'first':
            return 'Первый'
        case 'second':
            return 'Второй'
        case 'third':
            return 'Третий'
    }
}
