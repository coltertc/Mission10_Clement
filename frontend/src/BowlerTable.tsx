import { useEffect, useState } from 'react'
import type { Bowler } from './types/bowler'

// Displays a table of bowlers (Marlins and Sharks) fetched from the API.
function BowlerTable() {
  const [bowlers, setBowlers] = useState<Bowler[]>([])

  // Fetch bowlers from the backend when the component mounts.
  useEffect(() => {
    const fetchBowlers = async () => {
      const response = await fetch('https://localhost:7012/api/Bowlers')
      const data = await response.json()
      setBowlers(data)
    }

    fetchBowlers()
  }, [])

  return (
    <table>
      <thead>
        <tr>
          <th>Bowler Name</th>
          <th>Team</th>
          <th>Address</th>
          <th>City</th>
          <th>State</th>
          <th>Zip</th>
          <th>Phone</th>
        </tr>
      </thead>
      <tbody>
        {bowlers.map((b) => (
          <tr key={b.bowlerId}>
            <td>
              {b.firstName} {b.middleInit ? `${b.middleInit} ` : ''}
              {b.lastName}
            </td>
            <td>{b.teamName}</td>
            <td>{b.address}</td>
            <td>{b.city}</td>
            <td>{b.state}</td>
            <td>{b.zip}</td>
            <td>{b.phoneNumber}</td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}

export default BowlerTable
