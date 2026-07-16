function login() {
    let email = document.getElementById("loginemail").value;
    let pass = document.getElementById("loginpassword").value;

    if (!email || !pass) {
        document.getElementById("loginErr").innerText = "All fields required";
        return;
    }

    get("users").then(users => {

        let user = users.find(u =>
            u.email === email && u.password === pass
        );

        if (user) {
            localStorage.setItem("currentUser", JSON.stringify(user));
            localStorage.setItem("login", "true");
            localStorage.setItem("user", user.email);
            localStorage.setItem("role", user.role);
            alert("Login Successful");
            showLoginState();
            if (user.role === "admin") {
                loadAdminDashboard();
            } else {
                goHome();
            }
        }
        else{
            document.getElementById("loginErr").innerText = "Invalid credentials";
            return;
        }

    });
}

function register() {

    let user = {
        name: document.getElementById("name").value,
        dob: document.getElementById("dob").value,
        address: document.getElementById("address").value,
        phone: document.getElementById("phone").value,
        role: document.getElementById("role").value,
        email: document.getElementById("email").value,
        password: document.getElementById("password").value
    };
    if (!user.name || !user.phone || !user.email || !user.password) {
        alert("All fields required");
        return;
    }
    if (!/^\d{10}$/.test(user.phone)) {
        alert("Invalid phone");
        return;
    }

    post("users", user).then(() => {
        alert("Registered Successfully");
        loadPage("login.html");
    });
}

function logout() {
    localStorage.clear();
    //updateNavbar();
    localStorage.setItem("currentPage", "login");
    localStorage.removeItem("currentUser");
    alert("Logged out successfully");
    location.reload();
}