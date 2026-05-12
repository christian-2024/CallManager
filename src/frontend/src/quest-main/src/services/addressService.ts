import { StateApiItem, StateOption, CityApiItem, CityOption, PaginationResponse } from "@/types/address";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;
const TOKEN_BASE = import.meta.env.TOKEN;

function getAuthHeader() {
	const token = TOKEN_BASE;
	return token ? { Authorization: `Bearer ${token}` } : {};
}

export const addressService = {
	async getStates(): Promise<StateOption[]> {
		const response = await fetch(`${API_BASE_URL}/State/get-all-state`, {
			method: "GET",
			headers: {
				"Content-Type": "application/json",
				...getAuthHeader(),
			},
		});

		if (!response.ok) throw new Error("Erro ao buscar estados");

		const payload = (await response.json()) as PaginationResponse<StateApiItem> | StateApiItem[];
		const items = Array.isArray(payload) ? payload : payload.items ?? [];

		return items
			.map((item) => ({
				id: String(item.id ?? item.stateId ?? item.uf ?? item.sigla ?? "").trim(),
				name: String(item.name ?? item.nome ?? item.uf ?? item.sigla ?? "").trim(),
			}))
			.filter((state) => state.id && state.name)
			.sort((a, b) => a.name.localeCompare(b.name, "pt-BR"));
	},

	async getCitiesByState(selectedState: string): Promise<CityOption[]> {
		if (!selectedState.trim()) return [];

		const stateId = selectedState.trim();
		const searchParams = new URLSearchParams({
			StateId: stateId,
			PageNumber: "1",
			PageSize: "1000",
		});

		const response = await fetch(`${API_BASE_URL}/City/get-all-cities?${searchParams.toString()}`, {
			method: "GET",
			headers: {
				"Content-Type": "application/json",
				...getAuthHeader(),
			},
		});

		if (!response.ok) throw new Error("Erro ao buscar cidades");

		const payload = (await response.json()) as PaginationResponse<CityApiItem> | CityApiItem[];
		const items = Array.isArray(payload) ? payload : payload.items ?? [];

		return items
			.map((item) => ({
				id: String(item.id ?? item.cityId ?? item.name ?? item.nome ?? "").trim(),
				name: String(item.name ?? item.nome ?? "").trim(),
				stateId:
					String(
						item.stateId ??
						item.idState ??
						item.state?.id ??
						item.state?.stateId ??
						item.uf ??
						item.sigla ??
						item.state?.uf ??
						item.state?.sigla ??
						"",
					).trim() || undefined,
			}))
			.filter((city) => city.id && city.name)
			.sort((a, b) => a.name.localeCompare(b.name, "pt-BR"));
	},
};
