function init() {
    updateNavbar();
    localStorage.removeItem("selectedLocation");

    let page = localStorage.getItem("currentPage");
    if(page === "admin"){
        loadAdminDashboard();
    }
    else {
        showLoginState();
    }
}
function goHome() {

    document.getElementById("moviesection").style.display = "block";
    document.getElementById("theaterSection").style.display = "block";
    document.getElementById("content").innerHTML = "";
    loadMovies();
    loadAllTheaters();
}

function showLoginState() {
    const user = JSON.parse(localStorage.getItem("currentUser"));
    const role = localStorage.getItem("role");

    const loginbtn = document.getElementById("loginBtn");
    const profileicon = document.getElementById("profileIcon");
    const nav = document.getElementById("navButtons");

    if (user) {
        loginbtn.classList.add("d-none");
        profileicon.classList.remove("d-none");

    } else {
        loginbtn.classList.remove("d-none");
        profileicon.classList.add("d-none");
        nav.innerHTML="";
    }
    document.getElementById("moviesection").style.display = "block";
    document.getElementById("theaterSection").style.display = "block";
    //document.getElementById("content").innerHTML = "";
    loadMovies();
    loadAllTheaters();
}
//  Load any page dynamically
function loadPage(page) {

    // Hide movies
    document.getElementById("moviesection").style.display = "none";
    document.getElementById("theaterSection").style.display = "none";

    fetch(`pages/${page}`)
        .then(res => res.text())
        .then(html => {
            document.getElementById("content").innerHTML = html;
        })
        .catch(err => console.log(err));
}
// ---------------- NAVBAR ----------------
function updateNavbar() {

    let nav = document.getElementById("navButtons");
    if(nav){
        nav.innerHTML="";
    }
}

function changeLocation(location) {

    if (!location) {
        localStorage.removeItem("selectedLocation");
    } else {
        localStorage.setItem("selectedLocation", location);
    }

    goHome(); 
    
}

function openSidebar() {
    document.getElementById("sidebar").classList.add("active");
    document.getElementById("overlay").classList.add("active");
}

function closeSidebar() {
    document.getElementById("sidebar").classList.remove("active");
    document.getElementById("overlay").classList.remove("active");
}

function loadProfile() {
    closeSidebar();

    const user = JSON.parse(localStorage.getItem("currentUser"));

    if (!user) {
        alert("Please login first");
        return;
    }

    // HIDE HOME SECTIONS
    document.getElementById("moviesection").style.display = "none";
    document.getElementById("theaterSection").style.display = "none";

    // SHOW CONTENT
    const content = document.getElementById("content");
    content.style.display = "block";

    fetch("pages/profile.html")
        .then(res => res.text())
        .then(html => {

            content.innerHTML = html;

            // Fill user details
            document.getElementById("p_name").innerText = user.name;
            document.getElementById("p_dob").innerText = user.dob;
            document.getElementById("p_address").innerText = user.address;
            document.getElementById("p_phone").innerText = user.phone;
            document.getElementById("p_email").innerText = user.email;
            document.getElementById("p_role").innerText = user.role || "User";
        });
}