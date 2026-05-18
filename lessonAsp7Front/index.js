const url = `http://localhost:5068/api/student`


const students = document.getElementById("students")

const butG = document.getElementById("getAll")
butG.addEventListener("click", async function(){
    var st = await getStudents();
    students.innerHTML = renderS(st);
})

const butStudentsById = document.getElementById("getById")
butStudentsById.addEventListener("click", async function(){
    const id = prompt("Enter student ID:");
    var st = await getStudentById(parseInt(id))
    
        students.innerHTML = `
        <div>
            <p>${st.name}</p>
            <p>${st.email}</p>
        </div>
        `
})

const butUpdate = document.getElementById("update")
butUpdate.addEventListener("click", async function() {
    const id = prompt("Enter id of student you want to update:")

    const nameN = prompt("Enter new name:")
     const emailN = prompt("Enter new email:")
     var st = await updateStudent(id, {
        id: parseInt(id),
        name: nameN,
        email: emailN 
     })

     const all = await getStudents();
     students.innerHTML = renderS(all)
})



const butCreate = document.getElementById("create")
butCreate.addEventListener("click", async function(){
    const nameC = prompt("Enter name: ")
    const emailC = prompt("Enter email: ")

    var st = await createStudent({
        name: nameC,
        email: emailC
    })

    const all = await getStudents();
    students.innerHTML = renderS(all)
})



const butDelete = document.getElementById("delete");
butDelete.addEventListener("click", async function(){
    const id = prompt("Enter id to delete")


    await deleteStudent(parseInt(id))

    const all = await getStudents();
    students.innerHTML = renderS(all)
})

async function getStudents() {
    const response = await fetch(url);
    const data = await response.json();
    console.log(data);
    return data;
}

function renderS(data){
    return data.map(s => `
        <div>
            <p>${s.name}</p>
            <p>${s.email}</p>
            <br>
        </div>
        `).join("");
}

async function getStudentById(id){
    const response = await fetch(`${url}/${id}`)
    const data =  await response.json();
    return data;
}

async function updateStudent(id, student){
    const response = await fetch(`${url}/${id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(student)
    });

    return response.ok;
}

async function createStudent(student){
    const response = await fetch(url, {
        method : "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(student)
    });
    return response.ok;
}


async function deleteStudent(id){
    const response = await fetch(`${url}/${id}`,{
        method: "DELETE"

    })
    return response.ok;
}