// Auto Generated Code By excel2json
// https://neil3d.gitee.io/coding/excel2json.html
// Generate From TypeDef.xlsx

package config

type JobType int

const (
	JobType_Zhanshi JobType = 1 // 战士
	JobType_Fashi   JobType = 2 // 猎人
	JobType_Lieren  JobType = 3 // 法师
)

// String 实现 JobType 的字符串序列化
func (t JobType) String() string {
	switch t {
	case JobType_Zhanshi:
		return "Zhanshi"
	case JobType_Fashi:
		return "Fashi"
	case JobType_Lieren:
		return "Lieren"
	default:
		return "unknown"
	}
}

type ItemType int

const (
	ItemType_Jinbi   ItemType = 1 // 金币
	ItemType_Jingyan ItemType = 2 // 经验
	ItemType_Zuanshi ItemType = 3 // 钻石
)

// String 实现 ItemType 的字符串序列化
func (t ItemType) String() string {
	switch t {
	case ItemType_Jinbi:
		return "Jinbi"
	case ItemType_Jingyan:
		return "Jingyan"
	case ItemType_Zuanshi:
		return "Zuanshi"
	default:
		return "unknown"
	}
}
