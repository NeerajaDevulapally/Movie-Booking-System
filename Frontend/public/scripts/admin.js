function loadAdminDashboard() {
    localStorage.setItem("currentPage", "admin");
    document.getElementById("moviesection").style.display = "none";
    document.getElementById("theaterSection").style.display = "none";

    fetch("pages/admin.html")
        .then(res => res.text())
        .then(html => {
            document.getElementById("content").innerHTML = html;
        });
}

/* ================= MOVIES ================= */
function showAdminMovies() {

    get("movies").then(movies => {
        let html = `
            <h4 class="mb-3">🎬 Movies Management</h4>
            <button class="btn btn-primary mb-3" onclick="addMovieForm()">
                + Add Movie
            </button>

            <div class="table-responsive">
                <table class="table table-bordered table-hover align-middle">
                    <thead class="table-dark">
                        <tr>
                            <th>Movie ID</th>
                            <th>Title</th>
                            <th>Genre</th>
                            <th>Actors</th>
                            <th class="text-center">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
        `;
        movies.forEach(m => {
            html += `
                <tr>
                    <td>${m.id}</td>
                    <td>${m.Title}</td>
                    <td>${m.Genre}</td>
                    <td>${m.Actors}</td>
                    <td class="text-center">

                        <button class="btn btn-danger btn-sm"
                                onclick="deleteMovie('${m.id}')">
                            Delete
                        </button>
                    </td>
                </tr>
            `;
        });
        html += `
                    </tbody>
                </table>
            </div>
        `;
        document.getElementById("adminContent").innerHTML = html;
    });
}

function addMovieForm() {

    let html = `
        <h4>Add Movie</h4>
        <input id="title" class="form-control mb-2" placeholder="Title">
        <input type="date" id="year" class="form-control mb-2" placeholder="Year">
        <input id="genre" class="form-control mb-2" placeholder="Genre">
        <input id="actors" class="form-control mb-2" placeholder="Actors">
        <input id="poster" class="form-control mb-2" placeholder="Poster">

        <button class="btn btn-success" onclick="saveMovie()">Save</button>
    `;
    document.getElementById("adminContent").innerHTML = html;
}

function saveMovie() {
    get("movies").then(movies => {
        
        let movie = {
            Title: document.getElementById("title").value,
            Year: document.getElementById("year").value,
            Genre: document.getElementById("genre").value,
            Actors: document.getElementById("actors").value,
            Poster: document.getElementById("poster").value
        };
        post("movies", movie).then(() => showAdminMovies());
    });
}

function deleteMovie(id) {
    get("movies").then(movies=> {
        let movie = movies.find(m => m.id == id);

        if(movie){
            del(`movies/${movie.id}`).then(() => showAdminMovies());
        }
        else{
            alert("Movie not found");
        }
    });
}
/* ================= THEATERS ================= */
function showAdminTheaters() {

    get("theaters").then(theaters => {
        let html = `
            <h4 class="mb-3">🎬 Theaters Management</h4>

            <button class="btn btn-primary mb-3" onclick="addTheaterForm()">
                + Add Theater
            </button>
            <div class="table-responsive">
                <table class="table table-bordered table-hover align-middle">
                    <thead class="table-dark">
                        <tr>
                            <th>Theater ID</th>
                            <th>Name</th>
                            <th>Movie IDs</th>
                            <th>Location</th>
                            <th class="text-center">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
        `;
        theaters.forEach(t => {
            html += `
                <tr>
                    <td>${t.id}</td>
                    <td>${t.name}</td>
                    <td>${t.movieIds}</td>
                    <td>${t.location}</td>

                    <td class="text-center">

                        <button class="btn btn-danger btn-sm"
                                onclick="deleteTheater('${t.id}')">
                            Delete
                        </button>
                    </td>
                </tr>
            `;
        });
        html += `
                    </tbody>
                </table>
            </div>
        `;
        document.getElementById("adminContent").innerHTML = html;
    });
}

function addTheaterForm() {
    get("movies").then(movies => {

        let options = movies.map(m =>
            `<option value="${m.id}">${m.Title}</option>`
        ).join("");

        let html = `
            <h4>Add Theater</h4>

            <input id="name" class="form-control mb-2" placeholder="Name">
            <input id="location" class="form-control mb-2" placeholder="Location">

            <label>Select Movies</label>
            <select id="movieIds" class="form-control mb-2" multiple>
                ${options}
            </select>

            <button class="btn btn-success" onclick="saveTheater()">Save</button>
        `;

        document.getElementById("adminContent").innerHTML = html;
    });
}

function saveTheater() {
    let selected = Array.from(document.getElementById("movieIds").selectedOptions)
                       .map(opt => opt.value);
    let theater = {
        name: document.getElementById("name").value,
        movieIds: selected,
        location: document.getElementById("location").value
    };
    post("theaters", theater).then(() => showAdminTheaters());
}

function deleteTheater(id) {
    get("theaters").then(theaters=> {
        let theater = theaters.find(t => t.id == id);

        if(theater){
            del(`theaters/${id}`).then(() => showAdminTheaters());
        }
        else{
            alert("Theater not found");
        }
    });
}

/* ================= Screens ================= */
function showAdminScreens() {

    get("screens").then(screens => {

        let html = `
            <h4 class="mb-3">🎬 Screens Management</h4>

            <button class="btn btn-primary mb-3" onclick="addScreenForm()">
                + Add Screen
            </button>
            <div class="table-responsive">
                <table class="table table-bordered table-hover align-middle">

                    <thead class="table-dark">
                        <tr>
                            <th>Screen ID</th>
                            <th>Theater ID</th>
                            <th>Name</th>
                            <th>Movie IDs</th>

                            <th class="text-center">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
        `;
        screens.forEach(s => {
            html += `
                <tr>
                    <td>${s.id}</td>
                    <td>${s.theaterId}</td>
                    <td>${s.name}</td>
                    <td>${s.movieIds}</td>
                    <td class="text-center">

                        <button class="btn btn-danger btn-sm"
                                onclick="deleteScreen('${s.id}')">
                            Delete
                        </button>
                    </td>
                </tr>
            `;
        });
        html += `
                    </tbody>
                </table>
            </div>
        `;
        document.getElementById("adminContent").innerHTML = html;
    });
}

function addScreenForm() {
    get("movies").then(movies => {

        let options = movies.map(m =>
            `<option value="${m.id}">${m.Title}</option>`
        ).join("");

        let html = `
            <h4>Add Screen</h4>

            <input id="theaterid" class="form-control mb-2" placeholder="Theater Id">
            <input id="name" class="form-control mb-2" placeholder="Screen Name">

            <label>Select Movies</label>
            <select id="movieIds" class="form-control mb-2" multiple>
                ${options}
            </select>

            <button class="btn btn-success" onclick="saveScreen()">Save</button>
        `;

        document.getElementById("adminContent").innerHTML = html;
    });
}

function saveScreen() {
    let selected = Array.from(document.getElementById("movieIds").selectedOptions)
                       .map(opt => opt.value);
    let screen = {
        theaterId: document.getElementById("theaterid").value,
        name: document.getElementById("name").value,
        movieIds: selected
    };
    post("screens", screen).then(() => showAdminScreens());
}

function deleteScreen(id) {
    get("screens").then(screens=> {
        let screen = screens.find(s => s.id == id);

        if(screen){
            del(`screens/${id}`).then(() => showAdminScreens());
        }
        else{
            alert("Screens not found");
        }
    });
}

/* ================= SHOWS ================= */
function showAdminShows() {

    get("shows").then(shows => {

        let html = `
            <h4 class="mb-3">🎬 Shows Management</h4>

            <button class="btn btn-primary mb-3" onclick="addShowForm()">
                + Add Show
            </button>
            <div class="table-responsive">
                <table class="table table-bordered table-hover align-middle">

                    <thead class="table-dark">
                        <tr>
                            <th>Show ID</th>
                            <th>Date</th>
                            <th>Time</th>
                            <th>Price</th>
                            <th class="text-center">Actions</th>
                        </tr>
                    </thead>

                    <tbody>
        `;
        shows.forEach(sh => {
            html += `
                <tr>
                    <td>${sh.id}</td>
                    <td>${sh.date}</td>
                    <td>${sh.time}</td>
                    <td>₹${sh.price}</td>

                    <td class="text-center">

                        <button class="btn btn-danger btn-sm"
                                onclick="deleteShow('${sh.id}')">
                            Delete
                        </button>
                    </td>
                </tr>
            `;
        });
        html += `
                    </tbody>
                </table>
            </div>
        `;
        document.getElementById("adminContent").innerHTML = html;
    });
}

function addShowForm() {

    let html = `
        <h4>Add Show</h4>
        <input id="movieid" class="form-control mb-2" placeholder="Enter MovieId">
        <input id="screenid" class="form-control mb-2" placeholder="ScreenId">
        <input type="date" id="date" class="form-control mb-2" placeholder="Date">
        <input id="time" class="form-control mb-2" placeholder="Time">
        <input id="price" class="form-control mb-2" placeholder="Price">

        <button class="btn btn-success" onclick="saveShow()">Save</button>
    `;
    document.getElementById("adminContent").innerHTML = html;
}

function saveShow() {

    let show = {
        movieId: document.getElementById("movieid").value,
        screenId: document.getElementById("screenid").value,
        date: document.getElementById("date").value,
        time: document.getElementById("time").value,
        price: document.getElementById("price").value
    };
    post("shows", show).then(() => showAdminShows());
}

function deleteShow(id) {
    get("shows").then(shows=> {
        let show = shows.find(s => s.id == id);

        if(show){
           del(`shows/${id}`).then(() => showAdminShows());
        }
        else{
            alert("Show not found");
        }
    });
}
/* ================= BOOKINGS ================= */

function showBookings() {

    get("bookings").then(data => {

        let html = "<h4>Bookings</h4>";

        data.forEach(b => {
            html += `
                <div class="card p-2 mb-2">
                    <p>${b.user}</p>
                    <p>Tickets: ${b.tickets}</p>
                    <p>Total: ₹${b.total}</p>
                </div>
            `;
        });
        document.getElementById("adminContent").innerHTML = html;
    });
}