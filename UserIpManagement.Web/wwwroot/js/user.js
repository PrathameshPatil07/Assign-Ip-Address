

let createdUserId = null;
let ipList = [];


   //1. CREATE USER  

async function submitUserDetails() {
    const user = {
        username: document.getElementById("username").value.trim(),
        password: document.getElementById("password").value.trim(),
        email: document.getElementById("email").value.trim(),
        birthdate: document.getElementById("birthdate").value,
        address: document.getElementById("address").value.trim(),
        allowedIps: []   // always empty for step 1
    };

    const response = await fetch("https://localhost:7119/api/user/create", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(user)
    });

    const result = await response.json();

    if (response.ok) {
        // Store ONLY the numerical ID regardless of what backend returns
        createdUserId = result.data?.userId ?? result.data;
       
        console.log("Created User ID =", createdUserId);

        alert("User created successfully! Now add IP addresses.");
    } else {
        alert("Error: " + result.message);
    }
}


   //2. ADD IP

function addIp() {
    const ip = document.getElementById("ipInput").value.trim();
    if (!ip) return alert("Please enter a valid IP.");

    ipList.push(ip);
    document.getElementById("ipInput").value = "";
    renderIpTable();
}


   //3. RENDER IP TABLE

//function renderIpTable() {
//    const tbody = document.querySelector("#ipTable tbody");
//    tbody.innerHTML = "";

//    ipList.forEach((ip, index) => {
//        tbody.innerHTML += `
//            <tr>
//                <td>${createdUserId ?? "N/A"}</td>
//                <td>${ip}</td>
//                <td>
//                    <button class="btn btn-warning btn-sm" onclick="editIp(${index})">Edit</button>
//                    <button class="btn btn-danger btn-sm" onclick="deleteIp(${index})">Delete</button>
//                </td>
//            </tr>`;
//    });
//}

function renderIpTable() {
    const tbody = document.querySelector("#ipTable tbody");
    tbody.innerHTML = "";

    let iphtml = "";

    ipList.forEach(ip => {
        iphtml += `${ip}<br>`;
    });

    tbody.innerHTML = `
        <tr>
            <td>${createdUserId ?? "N/A"}</td>
            <td>${iphtml}</td>
            <td>
                <button class="btn btn-warning btn-sm" onclick="editIpSelector()">Edit</button>
                <button class="btn btn-danger btn-sm" onclick="deleteIpSelector()">Delete</button>
            </td>
        </tr>
    `;
}

function editIpSelector() {
    if (ipList.length === 0) {
        alert("No IPs to edit.");
        return;
    }

    let list = ipList.map((ip, i) => `${i + 1}. ${ip}`).join("\n");

    let choice = prompt(`Select IP number to edit:\n\n${list}`);

    if (!choice) return;

    let index = Number(choice) - 1;

    if (isNaN(index) || index < 0 || index >= ipList.length) {
        alert("Invalid IP number.");
        return;
    }

    let newIp = prompt("Enter new IP:", ipList[index]);

    if (newIp && newIp.trim() !== "") {
        ipList[index] = newIp.trim();
        renderIpTable();
    }
}

function deleteIpSelector() {
    if (ipList.length === 0) {
        alert("No IPs to delete.");
        return;
    }

    let list = ipList.map((ip, i) => `${i + 1}. ${ip}`).join("\n");

    let choice = prompt(`Select IP number to delete:\n\n${list}`);

    if (!choice) return;

    let index = Number(choice) - 1;

    if (isNaN(index) || index < 0 || index >= ipList.length) {
        alert("Invalid IP number.");
        return;
    }

    ipList.splice(index, 1);
    renderIpTable();
}






  // 4. EDIT IP

function editIp(index) {
    let newIp = prompt("Edit IP:", ipList[index]);
    if (newIp && newIp.trim() !== "") {
        ipList[index] = newIp.trim();
        renderIpTable();
    }
}


   // 5. DELETE IP

function deleteIp(index) {
    if (confirm("Are you sure you want to delete this IP?")) {
        ipList.splice(index, 1);
        renderIpTable();
    }
}


   //6. SUBMIT FINAL UPDATE (Step 2)

async function submitAll() {
    if (!createdUserId)
        return alert("Create user first!");

    const data = {
        userId: createdUserId,
        birthdate: document.getElementById("birthdate").value,
        address: document.getElementById("address").value.trim(),
        allowedIps: [...ipList]
    };

    const response = await fetch("https://localhost:7119/api/user/update", {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });

    const result = await response.json();

    if (response.ok) {
        alert("User updated successfully!");
        window.location.href = "/User/Index";
    } else {
        alert("Error: " + result.message);
    }
}


   //7. LOAD USERS (LISTING PAGE)

async function loadUsersForList() {
    const response = await fetch("https://localhost:7119/api/user/all");
    const users = await response.json();

    const tbody = document.querySelector("#userListTable tbody");
    tbody.innerHTML = "";

    users.forEach((u, index) => {
        tbody.innerHTML += `
        <tr>
            <td>${index + 1}</td>
            <td>${u.username}</td>
            <td>${u.email}</td>
            <td>${new Date(u.birthdate).toLocaleDateString()}</td>
            <td>${u.allowedIps.join(", ")}</td>
            <td>
                <a class="btn btn-warning btn-sm" href="/User/Edit?userId=${u.userId}">Edit</a>
                <button class="btn btn-danger btn-sm" onclick="confirmDelete(${u.userId})">Delete</button>
            </td>
        </tr>`;
    });
}


//   8. LOAD USER FOR EDIT PAGE

async function loadUserForEdit(userId) {
    const response = await fetch(`https://localhost:7119/api/user/${userId}`);
    const result = await response.json();

    if (!result.data) {
        alert("User not found!");
        return;
    }

    const u = result.data;

    document.getElementById("username").value = u.username;
    document.getElementById("email").value = u.email;
    document.getElementById("birthdate").value = u.birthdate.split("T")[0];
    document.getElementById("address").value = u.address;

    // Convert API response format →like  ["192.128.1.1", "192.128.1.2"]
    ipList = u.allowedIps.map(x => {
        if (x.allowedIp) return x.allowedIp;
        if (Array.isArray(x.allowedIps)) return x.allowedIps[0];
        return x;
    });

    renderIpTable();
}


   //9. SAVE UPDATED USER

async function saveUpdatedUser() {
    const userId = Number(document.getElementById("userId").value);

    const data = {
        userId: userId,
        birthdate: document.getElementById("birthdate").value,
        address: document.getElementById("address").value.trim(),
        allowedIps: [...ipList]
    };

    const response = await fetch("https://localhost:7119/api/user/update", {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });

    const result = await response.json();

    if (response.ok) {
        alert("User updated successfully!");
        window.location.href = "/User/Index";
    } else {
        alert("Error: " + result.message);
    }
}


   //10. DELETE USER

async function confirmDelete(userId) {
    if (!confirm("Delete this user?")) return;

    const response = await fetch(`https://localhost:7119/api/user/delete/${userId}`, {
        method: "DELETE"
    });

    const result = await response.json();

    if (response.ok) {
        alert("User deleted!");
        window.location.href = "/User/Index";
    } else {
        alert("Error deleting user.");
    }
}




