// Shape of a bowler as returned by the API (Marlins/Sharks only).
export type Bowler = {
  bowlerId: number
  firstName: string
  middleInit?: string | null
  lastName: string
  teamName: string
  address: string
  city: string
  state: string
  zip: string
  phoneNumber: string
}
