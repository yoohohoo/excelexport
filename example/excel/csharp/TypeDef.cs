//
// Auto Generated Code By excel2json
// https://neil3d.gitee.io/coding/excel2json.html
// 1. 每个 Sheet 形成一个 Struct 定义, Sheet 的名称作为 Struct 的名称
// 2. 表格约定：第一行是变量名称，第二行是变量类型, 第三行是注释

// Generate From TypeDef.xlsx

// 需引用：using System.ComponentModel;

public enum Jobtype : int
{
	/// <summary>
	/// 战士
	/// </summary>
	[Description("战士")]
	Zhanshi = 1,
	/// <summary>
	/// 猎人
	/// </summary>
	[Description("猎人")]
	Fashi = 2,
	/// <summary>
	/// 法师
	/// </summary>
	[Description("法师")]
	Lieren = 3,
}

/// <summary>
/// Jobtype 枚举扩展方法
/// </summary>
public static class JobtypeExtensions
{
	/// <summary>
	/// 获取枚举成员的描述（Description特性）
	/// </summary>
	/// <param name="enumValue">枚举值</param>
	/// <returns>描述文本</returns>
	public static string GetDescription(this Jobtype enumValue)
	{
		var field = enumValue.GetType().GetField(enumValue.ToString());
		if (field == null) return enumValue.ToString();
		var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
		return attribute != null ? attribute.Description : enumValue.ToString();
	}
}
// 需引用：using System.ComponentModel;

public enum Itemtype : int
{
	/// <summary>
	/// 金币
	/// </summary>
	[Description("金币")]
	Jinbi = 1,
	/// <summary>
	/// 经验
	/// </summary>
	[Description("经验")]
	Jingyan = 2,
	/// <summary>
	/// 钻石
	/// </summary>
	[Description("钻石")]
	Zuanshi = 3,
}

/// <summary>
/// Itemtype 枚举扩展方法
/// </summary>
public static class ItemtypeExtensions
{
	/// <summary>
	/// 获取枚举成员的描述（Description特性）
	/// </summary>
	/// <param name="enumValue">枚举值</param>
	/// <returns>描述文本</returns>
	public static string GetDescription(this Itemtype enumValue)
	{
		var field = enumValue.GetType().GetField(enumValue.ToString());
		if (field == null) return enumValue.ToString();
		var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
		return attribute != null ? attribute.Description : enumValue.ToString();
	}
}
// 无效的TypeDef Sheet：行数不足4行或列数不足3列

// End of Auto Generated Code
