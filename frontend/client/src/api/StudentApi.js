

const BackendUrl = "http://localhost:5160/api/student/"

const GetStudents = async ()=>{
    const studentdata = await fetch(BackendUrl);
    return studentdata.json();
};


const DeleteStudent = async (id) => {
  const response = await fetch(`${BackendUrl}delete-student/${id}`, {
    method: "DELETE",
  });
  if (!response.ok) throw new Error("Failed to delete student");
  return true;
};



const UpdateStudent = async (updateddata)=>{
    const response = await fetch(BackendUrl + "update-student" , {
        method : "PUT",
        headers: {"Content-Type" : "application/json"},
        body : JSON.stringify(updateddata)
    })
};

export {GetStudents , DeleteStudent , UpdateStudent}