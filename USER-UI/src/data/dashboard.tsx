const employeeBarChart = [
     { employeeName: "Machine Operation", score: 85 },
     { employeeName: "Equipment Maintenance", score: 78 },
     { employeeName: "Inventory Handling", score: 92 },
     { employeeName: "File Assessment", score: 67 },
];

const distributionPieData = [
     {
          value: 90,
          name: "Pass",
     },
     {
          value: 10,
          name: "Fail",
     },
];

const moduleCompletionData = [
     { module: "Safety", completed: 80, notCompleted: 20 },
     { module: "Machine", completed: 65, notCompleted: 35 },
     { module: "Quality", completed: 70, notCompleted: 30 },
     { module: "Equipment", completed: 60, notCompleted: 40 },
];

const modulePercentageData: { moduleName: string; percentage: number }[] = [
     { moduleName: "Safety", percentage: 85 },
     { moduleName: "Equipment", percentage: 70 },
     { moduleName: "Quality", percentage: 75 },
     { moduleName: "Workplace", percentage: 60 },
];
const totalCompletedModuleData = [
     { date: "2024-02-01", completed: 5 },
     { date: "2024-02-02", completed: 8 },
     { date: "2024-02-03", completed: 12 },
     { date: "2024-02-04", completed: 20 },
     { date: "2024-02-05", completed: 18 },
     { date: "2024-02-06", completed: 25 },
     { date: "2024-02-07", completed: 30 },
     { date: "2024-02-08", completed: 27 },
     { date: "2024-02-09", completed: 35 },
     { date: "2024-02-10", completed: 40 },
];

const retakeFrequencyData = [
     { bin: 0, frequency: 12 },
     { bin: 1, frequency: 25 },
     { bin: 2, frequency: 18 },
     { bin: 3, frequency: 10 },
     { bin: 4, frequency: 8 },
     { bin: 5, frequency: 5 },
     { bin: 6, frequency: 3 },
     { bin: 7, frequency: 2 },
];

const retakeCountData = [
     {
          module: "Safety Procedures",
          retakeCount: 12,
     },
     {
          module: "Emergency Protocols",
          retakeCount: 8,
     },
     {
          module: "Fire Safety",
          retakeCount: 15,
     },
     {
          module: "First Aid Basics",
          retakeCount: 6,
     },
     {
          module: "Hazardous Materials",
          retakeCount: 10,
     },
     {
          module: "Workplace Ergonomics",
          retakeCount: 5,
     },
     {
          module: "Electrical Safety",
          retakeCount: 9,
     },
     {
          module: "Chemical Handling",
          retakeCount: 14,
     },
     {
          module: "Construction Site Safety",
          retakeCount: 7,
     },
     {
          module: "Machine Operation",
          retakeCount: 11,
     },
     {
          module: "PPE Usage",
          retakeCount: 13,
     },
];

const languageDistributionPieData = [
     { name: "Hindi", value: 40 },
     { name: "Bengali", value: 15 },
     { name: "Telugu", value: 10 },
     { name: "Marathi", value: 10 },
     { name: "Tamil", value: 8 },
     { name: "Gujarati", value: 7 },
     { name: "Urdu", value: 5 },
     { name: "Punjabi", value: 5 },
];

const languageByModuleData = [
     { language: "Hindi", modules: 50 },
     { language: "Bengali", modules: 30 },
     { language: "Telugu", modules: 25 },
     { language: "Marathi", modules: 20 },
     { language: "Tamil", modules: 18 },
     { language: "Gujarati", modules: 15 },
     { language: "Urdu", modules: 12 },
     { language: "Punjabi", modules: 10 },
];

const gameTimeDistributionData = [
     { name: "A", min: 10, q1: 25, median: 35, q3: 45, max: 55 },
     { name: "B", min: 15, q1: 30, median: 40, q3: 50, max: 60 },
     { name: "C", min: 12, q1: 22, median: 32, q3: 42, max: 52 },
     { name: "D", min: 18, q1: 28, median: 38, q3: 48, max: 58 },
     { name: "E", min: 14, q1: 24, median: 34, q3: 44, max: 54 },
];

const averageTimeTrendData = [
     { date: "Combat", avgTime: 12 },
     { date: "Exploration", avgTime: 15 },
     { date: "Quests", avgTime: 10 },
     { date: "Social Interaction", avgTime: 18 },
];

const employeeLeaderboard = [
     {
          rank: 1,
          employeeId: "EMP001",
          name: "Raj Sharma",
          department: "Sales",
          totalSales: 500000,
          completedProjects: 12,
          customerSatisfaction: 95,
          points: 980,
     },
     {
          rank: 2,
          employeeId: "EMP002",
          name: "Priya Verma",
          department: "Marketing",
          totalSales: 450000,
          completedProjects: 10,
          customerSatisfaction: 92,
          points: 940,
     },
     {
          rank: 3,
          employeeId: "EMP003",
          name: "Ankit Mehta",
          department: "Development",
          totalSales: 0,
          completedProjects: 15,
          customerSatisfaction: 97,
          points: 920,
     },
     {
          rank: 4,
          employeeId: "EMP004",
          name: "Neha Patel",
          department: "HR",
          totalSales: 0,
          completedProjects: 8,
          customerSatisfaction: 93,
          points: 850,
     },
     {
          rank: 5,
          employeeId: "EMP005",
          name: "Sameer Khan",
          department: "Sales",
          totalSales: 400000,
          completedProjects: 9,
          customerSatisfaction: 89,
          points: 830,
     },
     {
          rank: 6,
          employeeId: "EMP006",
          name: "Riya Malhotra",
          department: "Customer Support",
          totalSales: 0,
          completedProjects: 14,
          customerSatisfaction: 96,
          points: 820,
     },
     {
          rank: 7,
          employeeId: "EMP007",
          name: "Vikas Yadav",
          department: "IT Support",
          totalSales: 0,
          completedProjects: 10,
          customerSatisfaction: 90,
          points: 800,
     },
     {
          rank: 8,
          employeeId: "EMP008",
          name: "Shreya Nair",
          department: "Finance",
          totalSales: 0,
          completedProjects: 7,
          customerSatisfaction: 88,
          points: 780,
     },
     {
          rank: 9,
          employeeId: "EMP009",
          name: "Mohan Joshi",
          department: "Sales",
          totalSales: 350000,
          completedProjects: 6,
          customerSatisfaction: 85,
          points: 750,
     },
     {
          rank: 10,
          employeeId: "EMP010",
          name: "Kavita Singh",
          department: "Development",
          totalSales: 0,
          completedProjects: 12,
          customerSatisfaction: 91,
          points: 730,
     },
];

export {
     averageTimeTrendData,
     gameTimeDistributionData,
     languageByModuleData,
     languageDistributionPieData,
     retakeCountData,
     retakeFrequencyData,
     totalCompletedModuleData,
     modulePercentageData,
     moduleCompletionData,
     distributionPieData,
     employeeBarChart,
     employeeLeaderboard,
};
