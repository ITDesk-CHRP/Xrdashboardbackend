export const employeesData = [
  { id: "COM-001", name: "John Doe", response: "yes" },
  { id: "COM-002", name: "Jane Smith", response: "yes" },
  { id: "COM-003", name: "Robert Brown", response: "may be" },
  { id: "COM-004", name: "Emily Davis", response: "no" },
  { id: "COM-005", name: "Michael Johnson", response: "no response" },
  { id: "COM-006", name: "Sophia Williams", response: "may be" },
  { id: "COM-007", name: "David Wilson", response: "yes" },
  { id: "COM-008", name: "Emma Taylor", response: "yes" },
  { id: "COM-009", name: "James Anderson", response: "may be" },
  { id: "COM-010", name: "Olivia Martinez", response: "yes" },
  { id: "COM-011", name: "Liam Thomas", response: "yes" },
  { id: "COM-012", name: "Charlotte Lee", response: "may be" },
  { id: "COM-013", name: "Noah Harris", response: "yes" },
  { id: "COM-014", name: "Ava White", response: "yes" },
  { id: "COM-015", name: "Lucas Clark", response: "may be" },
];

export const eventParticipants = [
  {
    name: "John Doe",
    joinTime: "10:00 AM",
    leaveTime: "11:30 AM",
    inEventDuration: "1h 30m",
    rank: 1,
  },
  {
    name: "Jane Smith",
    joinTime: "10:05 AM",
    leaveTime: "11:00 AM",
    inEventDuration: "55m",
    rank: 2,
  },
  {
    name: "Robert Brown",
    joinTime: "10:10 AM",
    leaveTime: "11:15 AM",
    inEventDuration: "1h 5m",
    rank: 3,
  },
  {
    name: "Emily Davis",
    joinTime: "10:15 AM",
    leaveTime: "10:45 AM",
    inEventDuration: "30m",
    rank: 4,
  },
  {
    name: "Michael Johnson",
    joinTime: "10:20 AM",
    leaveTime: "11:40 AM",
    inEventDuration: "1h 20m",
    rank: 5,
  },
  {
    name: "Sophia Williams",
    joinTime: "10:25 AM",
    leaveTime: "11:10 AM",
    inEventDuration: "45m",
    rank: 6,
  },
  {
    name: "David Wilson",
    joinTime: "10:30 AM",
    leaveTime: "12:00 PM",
    inEventDuration: "1h 30m",
    rank: 7,
  },
  {
    name: "Emma Taylor",
    joinTime: "10:35 AM",
    leaveTime: "11:20 AM",
    inEventDuration: "45m",
    rank: 8,
  },
  {
    name: "James Anderson",
    joinTime: "10:40 AM",
    leaveTime: "11:25 AM",
    inEventDuration: "45m",
    rank: 9,
  },
  {
    name: "Olivia Martinez",
    joinTime: "10:45 AM",
    leaveTime: "12:15 PM",
    inEventDuration: "1h 30m",
    rank: 10,
  },
  {
    name: "Liam Thomas",
    joinTime: "10:50 AM",
    leaveTime: "11:55 AM",
    inEventDuration: "1h 5m",
    rank: 11,
  },
  {
    name: "Charlotte Lee",
    joinTime: "10:55 AM",
    leaveTime: "11:35 AM",
    inEventDuration: "40m",
    rank: 12,
  },
  {
    name: "Noah Harris",
    joinTime: "11:00 AM",
    leaveTime: "12:30 PM",
    inEventDuration: "1h 30m",
    rank: 13,
  },
  {
    name: "Ava White",
    joinTime: "11:05 AM",
    leaveTime: "12:10 PM",
    inEventDuration: "1h 5m",
    rank: 14,
  },
  {
    name: "Lucas Clark",
    joinTime: "11:10 AM",
    leaveTime: "11:50 AM",
    inEventDuration: "40m",
    rank: 15,
  },
];

export const attendanceBoardData = [
  {
    title: "Attended",
    value: "15",
  },
  {
    title: "Start - End Time",
    value: "12:30 PM - 8:00 PM",
  },
  {
    title: "Meeting Duration",
    value: "0.00Hrs",
  },
  {
    title: "Average Attendance",
    value: "50.88%",
  },
];

export interface IEventNoteProps {
  id: number;
  title: string;
  description: string;
  timestamp: string;
  author: string;
}

export const eventNotes: IEventNoteProps[] = [
  {
    id: 1,
    title: "Opening Remarks",
    description: "Event started with a welcome speech.",
    timestamp: "2025-03-01T10:00:00Z",
    author: "John Doe",
  },
  {
    id: 2,
    title: "Keynote Speech",
    description: "Guest speaker shared insights on technology trends.",
    timestamp: "2025-03-01T10:30:00Z",
    author: "Jane Smith",
  },
  {
    id: 3,
    title: "Q&A Session",
    description: "Participants asked questions about the topic.",
    timestamp: "2025-03-01T11:00:00Z",
    author: "Robert Brown",
  },
  {
    id: 4,
    title: "Break",
    description: "Short refreshment break for attendees.",
    timestamp: "2025-03-01T11:30:00Z",
    author: "Emily Davis",
  },
  {
    id: 5,
    title: "Panel Discussion",
    description: "Industry experts discussed key challenges.",
    timestamp: "2025-03-01T12:00:00Z",
    author: "Michael Johnson",
  },
  {
    id: 6,
    title: "Networking Session",
    description: "Attendees interacted and exchanged ideas.",
    timestamp: "2025-03-01T12:45:00Z",
    author: "Sophia Williams",
  },
  {
    id: 7,
    title: "Closing Remarks",
    description: "Event concluded with final thoughts.",
    timestamp: "2025-03-01T13:30:00Z",
    author: "David Wilson",
  },
];

export interface IEventLogProps {
  time: string;
  numberOfParticipants: number;
  description: string;
  date: string;
}

export const eventLogs: IEventLogProps[] = [
  {
    time: "10:00 AM",
    numberOfParticipants: 50,
    description: "Event started with an introduction.",
    date: "2025-03-01",
  },
  {
    time: "10:30 AM",
    numberOfParticipants: 55,
    description: "Keynote speech by guest speaker.",
    date: "2025-03-01",
  },
  {
    time: "11:00 AM",
    numberOfParticipants: 52,
    description: "Q&A session with participants.",
    date: "2025-03-01",
  },
  {
    time: "11:30 AM",
    numberOfParticipants: 50,
    description: "Break time for refreshments.",
    date: "2025-03-01",
  },
  {
    time: "12:00 PM",
    numberOfParticipants: 48,
    description: "Panel discussion on industry trends.",
    date: "2025-03-01",
  },
  {
    time: "12:45 PM",
    numberOfParticipants: 45,
    description: "Networking session among attendees.",
    date: "2025-03-01",
  },
  {
    time: "01:30 PM",
    numberOfParticipants: 40,
    description: "Closing remarks and vote of thanks.",
    date: "2025-03-01",
  },
];
