function loadBooking(show) {
    if (!show) {
        console.error("Invalid show passed to loadBooking:", show);
        return;
    }

    localStorage.setItem("ticketPrice", show.price);

    let html = `
        
        <div class="container mt-4">
            <div class="card shadow-sm p-3 mb-3">
                <h4>🎟 Booking Summary</h4>
                <p>📅 Date: ${show.date}</p>
                <p>⏰ Time: ${show.time}</p>
                <p>💰 Price per ticket: ₹${show.price}</p>
            </div>

            <div class="card p-3 shadow-sm mb-3">

                <label>No of Tickets</label>
                <input type="number" id="tickets" class="form-control mb-2" placeholder="No of tickets">

                <label>Payment Method</label>
                <select id="payment" class="form-control">
                    <option value="">Select</option>
                    <option value="Upi">Upi</option>
                    <option value="Card">Card</option>
                    <option value="Cash">Cash</option>
                </select>

            </div>

            <button class="btn btn-danger w-auto"
                onclick="makePayment()">
                Pay Now
            </button>

        </div>
    `;

    document.getElementById("content").innerHTML = html;
}

// FINAL BOOKING
function makePayment() {

    let tickets = Number(document.getElementById("tickets").value);
    let price = Number(localStorage.getItem("ticketPrice"));
    let method = document.getElementById("payment").value;

    if (!tickets || tickets <= 0) {
        alert("Enter valid tickets");
        return;
    }

    let total = tickets * price;

    let booking = {
        user: localStorage.getItem("user"),
        movieId: localStorage.getItem("selectedMovie"),
        theaterId: localStorage.getItem("selectedTheater"),
        screenId: localStorage.getItem("selectedScreen"),
        showId: localStorage.getItem("selectedShow"),
        tickets,
        paymentMethod: method,
        total
    };

    fetch("http://localhost:3000/bookings", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(booking)
    })
    .then(() => {

        alert("Booking Successful! Total ₹" + total);
        document.getElementById("content").innerHTML = `
            <div class="card p-4 text-center">
                <h3>🎉 Booking Confirmed</h3>
                <p>Your ticket has been booked successfully</p>
                <div class="d-flex justify-content-center mt-3">
                    <button class="btn btn-danger px-4 w-auto" onclick="goHome()">Back to Home</button>
                </div>
            </div>
        `;
    });
}


function loadBookingHistory() {

    closeSidebar();

    // Hide other sections
    document.getElementById("moviesection").style.display = "none";
    document.getElementById("theaterSection").style.display = "none";
    document.getElementById("content").style.display = "block";

    const user = JSON.parse(localStorage.getItem("currentUser"));

    fetch("./pages/bookingHistory.html")
        .then(res => res.text())
        .then(html => {

            document.getElementById("content").innerHTML = html;
            // Fetch all required data
            Promise.all([
                get("bookings"),
                get("movies"),
                get("theaters"),
                get("shows")
            ])
            .then(([bookings, movies, theaters, shows]) => {
                const container = document.getElementById("historyList");
                if (!container) return;
                // Filter current user bookings
                const userBookings = bookings.filter(b =>
                    b.user?.trim().toLowerCase() === user?.email?.trim().toLowerCase()
                );

                if (userBookings.length === 0) {
                    container.innerHTML = "<p>No bookings found</p>";
                    return;
                }
                // Convert IDs to names
                container.innerHTML = userBookings.map(b => {

                    const movie = movies.find(m => m.id == b.movieId);
                    const theater = theaters.find(t => t.id == b.theaterId);
                    const show = shows.find(s => s.id == b.showId);

                    return `
                    <div class="col-md-4 mb-3">
                        <div class="card shadow-sm">
                            <div class="card-body">

                                <h5>${movie ? movie.Title : "Unknown Movie"}</h5>

                                <p><strong>Theater:</strong> ${theater ? theater.name : "Unknown Theater"}</p>

                                <p><strong>Show Time:</strong> ${show ? show.time : "N/A"}</p>

                                <p><strong>Tickets:</strong> ${b.tickets}</p>

                                <p><strong>Payment:</strong> ${b.paymentMethod}</p>

                                <p><strong>Total:</strong> ₹${b.total}</p>
                                <button class="btn btn-danger btn-sm"
                                    onclick="cancelBooking('${b.id}')">
                                    Cancel
                                </button>

                            </div>
                        </div>
                    </div>
                    `;
                }).join("");

            })
            .catch(err => {
                console.error("Error loading booking data:", err);
            });

        })
        .catch(err => {
            console.error("Error loading HTML:", err);
        });
}

function cancelBooking(id) {

    get("bookings").then(bookings => {
        
            let booking = bookings.find(b => b.id == id);

            if(booking){
                del(`bookings/${id}`).then(() => alert("Booking Cancelled"));
                loadBookingHistory();   
            }
            else{
                alert("booking is not successfull");
            }
    });
}