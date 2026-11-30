window.ialsPizzaTheme = {
    get: function () {
        return localStorage.getItem("ials-pizza-theme") || "light";
    },

    set: function (theme) {
        document.documentElement.setAttribute("data-theme", theme);
        localStorage.setItem("ials-pizza-theme", theme);
    }
};
