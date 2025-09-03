import * as XLSX from "xlsx";

export interface ExportJsonToExcelProps<T> {
	data: T[];
	fileName: string;
}

export const exportJsonToExcel = ({
							    fileName,
							    data,
						    }: ExportJsonToExcelProps<unknown>) => {
	if (!data || data.length === 0) {
		console.warn("No data available for export");
		return;
	}
	
	const companyDomain = import.meta.env.VITE_COMPANY_DOMAIN || "default-company";
	
	const sanitizedFileName = fileName.startsWith(companyDomain)
		? fileName
		: `${companyDomain}-${fileName}`;
	
	const worksheet = XLSX.utils.json_to_sheet(data);
	const workbook = XLSX.utils.book_new();
	XLSX.utils.book_append_sheet(workbook, worksheet, "Sheet1");
	
	const finalFileName = sanitizedFileName.endsWith(".xlsx")
		? sanitizedFileName
		: `${sanitizedFileName}.xlsx`;
	
	XLSX.writeFile(workbook, finalFileName);
};
