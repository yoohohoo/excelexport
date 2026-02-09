package config

type (
	KV struct {
		Key   string `json:"key"`
		Value string `json:"value"`
	}

	KVC struct {
		Key   string `json:"key"`
		Value int    `json:"value"`
		Count int    `json:"count"`
	}
)
