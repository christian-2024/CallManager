export interface StateOption {
	id: string;
	name: string;
}

export interface CityOption {
	id: string;
	name: string;
	stateId?: string;
}

export type PaginationResponse<T> = {
	currentPage: number;
	itemsPerPage: number;
	totalItems: number;
	totalPages: number;
	items: T[];
};

export type StateApiItem = {
	id?: number | string;
	stateId?: number | string;
	uf?: string;
	sigla?: string;
	name?: string;
	nome?: string;
};

export type CityApiItem = {
	id?: number | string;
	cityId?: number | string;
	name?: string;
	nome?: string;
	stateId?: number | string;
	idState?: number | string;
	uf?: string;
	sigla?: string;
	state?: {
		id?: number | string;
		stateId?: number | string;
		name?: string;
		nome?: string;
		uf?: string;
		sigla?: string;
	};
};