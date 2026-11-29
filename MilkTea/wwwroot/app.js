window.milkTea = {
    login: async function (username, password, role) {
        try {
            const response = await fetch('/api/auth/login', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({ Username: username, Password: password, Role: role }),
                credentials: 'include'
            });

            const data = await response.json();
            return { success: response.ok, status: response.status, data: data };
        } catch (error) {
            return { success: false, status: 0, data: { message: error.message } };
        }
    },
    
    logout: async function () {
        try {
            const response = await fetch('/api/auth/logout', {
                method: 'POST',
                credentials: 'include'
            });

            return { success: response.ok };
        } catch (error) {
            return { success: false, error: error.message };
        }
    }
};