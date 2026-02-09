//
// Auto Generated Code By excel2json
// https://neil3d.gitee.io/coding/excel2json.html
// 1. 每个 Sheet 形成一个 Struct 定义, Sheet 的名称作为 Struct 的名称
// 2. 表格约定：第一行是变量名称，第二行是变量类型

// Generate From Role.xlsx

package config

import (
	"encoding/json"
	"fmt"
	"os"
)

type Charactor struct {
	ID       int      `json:"ID"`       // 索引
	Name     string   `json:"Name"`     // 名字
	ItemType ItemType `json:"ItemType"` // 道具类型
	JobType  JobType  `json:"JobType"`  // 职业类型
}

var CharactorList []Charactor
var CharactorMap map[int]*Charactor

func LoadCharactorConfig(jsonFilePath string) error {
	// 读取JSON文件内容
	fileData, err := os.ReadFile(jsonFilePath)
	if err != nil {
		return fmt.Errorf("读取Charactor配置文件失败: %w", err)
	}

	// 反序列化JSON到数组
	err = json.Unmarshal(fileData, &CharactorList)
	if err != nil {
		return fmt.Errorf("解析Charactor配置JSON失败: %w", err)
	}

	// 初始化CharactorMap并填充数据
	CharactorMap = make(map[int]*Charactor, len(CharactorList))
	for idx := range CharactorList {
		item := &CharactorList[idx]
		CharactorMap[item.ID] = item
	}

	fmt.Printf("成功加载Charactor配置，共%d条数据\n", len(CharactorList))
	return nil
}

func GetCharactorByID(id int) *Charactor {
	item, exists := CharactorMap[id]
	if !exists {
		fmt.Printf("警告：Charactor配置中未找到ID为%d的数据\n", id)
		return nil
	}

	return item
}

// End of Auto Generated Code
