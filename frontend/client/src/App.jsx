import { useState, useEffect } from 'react';
import { GetStudents , DeleteStudent} from './api/StudentApi';

function App() {
  const [students, setStudents] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchStudents = async () => {
      try {
        const data = await GetStudents();
        setStudents(data);
      } catch (error) {
        console.error('Error fetching students:', error);
      } finally {
        setLoading(false);
      }
    };

    fetchStudents();
  }, []);

  if (loading) {
    return (
      <div className="flex justify-center items-center h-screen">
        <div className="text-xl font-semibold text-gray-600 animate-pulse">Loading students...</div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-100 py-10 px-5">
      <h1 className="text-3xl font-bold text-center mb-10 text-blue-600">
        Student List
      </h1>

      <div className="grid gap-6 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 max-w-6xl mx-auto">
        {students.map((student) => (
          <div
            key={student.id}
            className="bg-white rounded-2xl shadow-md hover:shadow-xl transition-shadow duration-300 overflow-hidden"
          >
            <img
              src={student.image}
              alt={`${student.firstName} ${student.lastName}`}
              className="w-full h-48 object-cover"
            />
            <div className="p-4">
              <h2 className="text-xl font-semibold text-gray-800">
                {student.firstName} {student.lastName}
              </h2>
              <p className="text-sm text-gray-600 mt-1">{student.address}</p>

              <div className="mt-3 space-y-1 text-sm text-gray-700">
                <p><span className="font-medium">Phone:</span> {student.phoneNumber}</p>
                <p><span className="font-medium">Fees:</span> Rs. {student.fees}</p>
                <p><span className="font-medium">Enrolled:</span> {new Date(student.enrollmentDate).toLocaleDateString()}</p>
              </div>




             <div className="mt-3 flex justify-between">

  <button className="bg-blue-500 text-white px-4 py-1.5 rounded-lg hover:bg-blue-600 transition-colors duration-200"
  >
    Update
  </button>
  <button className="bg-red-500 text-white px-4 py-1.5 rounded-lg hover:bg-red-600 transition-colors duration-200"
  onClick={() => DeleteStudent(student.id)}>
    Delete
  </button>

</div>

            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

export default App;
