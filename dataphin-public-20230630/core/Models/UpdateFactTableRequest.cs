// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateFactTableRequest : TeaModel {
        /// <summary>
        /// <para>必填，以 JSON 对象传入。至少填写一项要修改的内容，未传的字段保留原值。以下示例会替换全部上游依赖。示例 {&quot;Schedule&quot;:{&quot;UpstreamNodes&quot;:[{&quot;NodeId&quot;:&quot;node_123&quot;}]}}。示例中的 ID、名称和表达式请替换为实际值。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public UpdateFactTableRequestCommand Command { get; set; }
        public class UpdateFactTableRequestCommand : TeaModel {
            /// <summary>
            /// <para>选填。省略保留字段，传入时必须是完整非空列表，遗漏的普通字段会被删除。保留系统分区的 ID、名称和类型。非分区和分区字段分别按数组相对顺序从 1 编号。事实表最多一个主键。</para>
            /// </summary>
            [NameInMap("Attributes")]
            [Validation(Required=false)]
            public List<UpdateFactTableRequestCommandAttributes> Attributes { get; set; }
            public class UpdateFactTableRequestCommandAttributes : TeaModel {
                /// <summary>
                /// <para>普通字段可选 REF（普通属性，新增默认值）、MEASURE（度量）。事件表和流程表另支持 EVENT_TIME（事件时间）。仅流程表支持 BIZ_PROCESS_BEGIN_TIME（开始时间）和 BIZ_PROCESS_END_TIME（结束时间）。仅快照表支持 SNAP_TIME（快照时间）。保留系统分区时省略此项。主键用 PrimaryKey 标识。</para>
                /// 
                /// <b>Example:</b>
                /// <para>REF</para>
                /// </summary>
                [NameInMap("AttributeType")]
                [Validation(Required=false)]
                public string AttributeType { get; set; }

                /// <summary>
                /// <para>仅流程事实表的 EVENT_TIME 字段使用。新增该类字段时必填，已有字段可沿用原值，传已上线的事件业务活动 ID。其他字段不要传。</para>
                /// 
                /// <b>Example:</b>
                /// <para>223386</para>
                /// </summary>
                [NameInMap("BizProcessId")]
                [Validation(Required=false)]
                public long? BizProcessId { get; set; }

                /// <summary>
                /// <para>新增字段必填，传计算引擎支持的数据类型，例如 BIGINT 或 STRING。修改已有字段时可省略，不可更改系统分区字段类型。</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>本字段读取的来源字段清单。每项对应一个来源别名。传入时全量替换，[] 清空，省略保留。修改来源别名时同步更新这里的引用。</para>
                /// </summary>
                [NameInMap("Dependencies")]
                [Validation(Required=false)]
                public List<UpdateFactTableRequestCommandAttributesDependencies> Dependencies { get; set; }
                public class UpdateFactTableRequestCommandAttributesDependencies : TeaModel {
                    /// <summary>
                    /// <para>每个 Dependencies 元素必填，填写 Sources 中已定义的 AliasName，如 src。匹配时忽略大小写。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>src</para>
                    /// </summary>
                    [NameInMap("AliasName")]
                    [Validation(Required=false)]
                    public string AliasName { get; set; }

                    /// <summary>
                    /// <para>每个 Dependencies 元素必填，非空的来源字段名数组，如 [&quot;order_id&quot;,&quot;amount&quot;]。填写源字段名，不含别名前缀，不接受空白项。</para>
                    /// </summary>
                    [NameInMap("FieldNames")]
                    [Validation(Required=false)]
                    public List<string> FieldNames { get; set; }

                }

                /// <summary>
                /// <para>选填，字段含义或使用说明，仅作用于当前字段。省略保留原值。</para>
                /// 
                /// <b>Example:</b>
                /// <para>关联普通维度的主键</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>选填，字段中文名。更新已有字段时省略保留原值。</para>
                /// 
                /// <b>Example:</b>
                /// <para>关联普通维度</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>目标字段的计算或取值表达式，如 src.order_id。引用来源字段时，别名须与 Sources 对应，并在 Dependencies 中列出用到的字段。省略保留原表达式。</para>
                /// 
                /// <b>Example:</b>
                /// <para>src.rpc_dim_id</para>
                /// </summary>
                [NameInMap("FieldLogicFragment")]
                [Validation(Required=false)]
                public string FieldLogicFragment { get; set; }

                /// <summary>
                /// <para>修改已有字段时必填，传草稿详情中的字段 ID，每个 ID 只能出现一次。新增字段省略 Id。不能用数组下标或字段名称代替 ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>223521</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>新增字段必填，已有字段省略沿用原名。表内字段名不区分大小写且必须唯一，不可重命名系统分区字段。</para>
                /// 
                /// <b>Example:</b>
                /// <para>rpc_dim_id</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>是否分区字段。系统分区必须保留原 ID，不可改为普通字段。分区字段不能设为主键或关联维度。</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Partition")]
                [Validation(Required=false)]
                public bool? Partition { get; set; }

                /// <summary>
                /// <para>是否主键。分区字段不可设为主键。新增时省略为 false，已有字段省略时保留原值。事实表最多一个主键。</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("PrimaryKey")]
                [Validation(Required=false)]
                public bool? PrimaryKey { get; set; }

                /// <summary>
                /// <para>非分区字段可关联维度。传入时完整替换，省略保留，[] 移除所有关联。分区字段不可传非空关联。</para>
                /// </summary>
                [NameInMap("Relations")]
                [Validation(Required=false)]
                public List<UpdateFactTableRequestCommandAttributesRelations> Relations { get; set; }
                public class UpdateFactTableRequestCommandAttributesRelations : TeaModel {
                    /// <summary>
                    /// <para>RelationType=USE_DEFAULT 时必填且不可为空白，用于未匹配的维度值。KEEP_ORIGINAL 时可省略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-1</para>
                    /// </summary>
                    [NameInMap("DefaultValue")]
                    [Validation(Required=false)]
                    public string DefaultValue { get; set; }

                    /// <summary>
                    /// <para>选填。TIME_ALIGN 按时间对齐，默认使用此项。MAXPT_ALIGN 使用最新分区。引用小时维度时只允许小时或分钟表按时间对齐，引用分钟维度时只允许分钟表按时间对齐。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TIME_ALIGN</para>
                    /// </summary>
                    [NameInMap("PartitionMappingType")]
                    [Validation(Required=false)]
                    public string PartitionMappingType { get; set; }

                    /// <summary>
                    /// <para>每条关联必填，传有查看权限的被引用维度表 ModelId。可从 ListLogicalTables 的 DIM 结果中选取。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("RefDimId")]
                    [Validation(Required=false)]
                    public long? RefDimId { get; set; }

                    /// <summary>
                    /// <para>选填，未匹配到维度值时的处理方式。KEEP_ORIGINAL 保留原值，默认使用此项。USE_DEFAULT 使用指定默认值，须同时传 DefaultValue。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>USE_DEFAULT</para>
                    /// </summary>
                    [NameInMap("RelationType")]
                    [Validation(Required=false)]
                    public string RelationType { get; set; }

                    /// <summary>
                    /// <para>每条关联必填，传非空维度角色标识，如 buyer。引用同一维度的不同业务角色应分别命名。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dim_c21c3ac0an</para>
                    /// </summary>
                    [NameInMap("Role")]
                    [Validation(Required=false)]
                    public string Role { get; set; }

                    /// <summary>
                    /// <para>选填，角色中文名，如买家。用于展示，不能代替 Role。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>关联普通维度</para>
                    /// </summary>
                    [NameInMap("RoleDisplayName")]
                    [Validation(Required=false)]
                    public string RoleDisplayName { get; set; }

                }

            }

            /// <summary>
            /// <para>选填，填写业务含义。省略时保留当前描述。可传空字符串清空，最多 1000 个字符。</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0a编辑f</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>选填，新的中文名。只修改中文名时也须保留其他必填参数。最多 128 个字符。</para>
            /// 
            /// <b>Example:</b>
            /// <para>联调c21c3ac0af</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>选填，按需更新已有调度配置，省略的子字段保留原值。</para>
            /// </summary>
            [NameInMap("Schedule")]
            [Validation(Required=false)]
            public UpdateFactTableRequestCommandSchedule Schedule { get; set; }
            public class UpdateFactTableRequestCommandSchedule : TeaModel {
                /// <summary>
                /// <para>选填。调整运行时间时填写 Cron 表达式，须与逻辑表已有的数据时效和项目调度规则一致。例如日表每天凌晨 2 点运行可传 0 0 2 * * ?。仅调整资源组或上游依赖时省略。</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 0 0 * * ?</para>
                /// </summary>
                [NameInMap("CronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>选填，调度资源组 ID 字符串。使用当前项目有权使用的资源组 ID，省略保留现有配置。</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                /// <summary>
                /// <para>选填。保存草稿时，省略或传 null 保留现有依赖，传 [] 清空全部依赖，传非空数组全量替换。可使用 ParseLogicalTableDependency 返回的 Data.UpstreamNodes，也可按 NodeId 手动配置或与解析结果合并。提交时至少需要一个有效的本周期上游节点（DependencyPeriod.DependencyPeriodType=CURRENT_PERIOD）。仅配置跨周期依赖可能导致提交失败，错误码为 NONE_DEPENDENCY。若没有本周期业务上游且 Data.RootNode 可用，可将其作为本周期依赖加入数组，并保留所需的跨周期节点。项目根节点只能使用 CURRENT_PERIOD。</para>
                /// </summary>
                [NameInMap("UpstreamNodes")]
                [Validation(Required=false)]
                public List<UpdateFactTableRequestCommandScheduleUpstreamNodes> UpstreamNodes { get; set; }
                public class UpdateFactTableRequestCommandScheduleUpstreamNodes : TeaModel {
                    /// <summary>
                    /// <para>是否需要手动补充产出任务。为 true 且缺少 NodeId 时，保留来源表名并核实上游。按已知 NodeId 手动关联时可省略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AddManually")]
                    [Validation(Required=false)]
                    public bool? AddManually { get; set; }

                    /// <summary>
                    /// <para>是否为自动解析所得的依赖。复用结果时保留原值。手工指定 NodeId 时可直接省略，默认为 false。没有 NodeId 时默认 true。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AutoParse")]
                    [Validation(Required=false)]
                    public bool? AutoParse { get; set; }

                    /// <summary>
                    /// <para>节点业务类型。SCRIPT 表示脚本节点，LOGICAL_TABLE 表示逻辑表节点。手动指定 NodeId 时可省略，若填写必须与节点实际类型相符。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SCRIPT</para>
                    /// </summary>
                    [NameInMap("BizType")]
                    [Validation(Required=false)]
                    public string BizType { get; set; }

                    /// <summary>
                    /// <para>依赖的上游字段名数组。只依赖表时可以是空数组。填写时各字段名不可为空白。</para>
                    /// </summary>
                    [NameInMap("DependFields")]
                    [Validation(Required=false)]
                    public List<string> DependFields { get; set; }

                    /// <summary>
                    /// <para>依赖哪个调度周期的上游实例。省略时按调度配置补齐。指定时必须填写 DependencyPeriodType，手动自依赖不能指向本周期。</para>
                    /// </summary>
                    [NameInMap("DependencyPeriod")]
                    [Validation(Required=false)]
                    public UpdateFactTableRequestCommandScheduleUpstreamNodesDependencyPeriod DependencyPeriod { get; set; }
                    public class UpdateFactTableRequestCommandScheduleUpstreamNodesDependencyPeriod : TeaModel {
                        /// <summary>
                        /// <para>提供 DependencyPeriod 时必填。CURRENT_PERIOD 表示当日，LAST_PERIOD 表示前一日，LAST_N_PERIOD 表示前 N 日，LAST_24_HOUR 表示本次定时运行时间之前的 24 小时。自依赖不可选 CURRENT_PERIOD。项目根节点沿用 CURRENT_PERIOD。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>CURRENT_PERIOD</para>
                        /// </summary>
                        [NameInMap("DependencyPeriodType")]
                        [Validation(Required=false)]
                        public string DependencyPeriodType { get; set; }

                        /// <summary>
                        /// <para>DependencyPeriodType=LAST_N_PERIOD 时必填，按天传偏移量，例如 3 表示向前偏移 3 天。与产品界面一致，建议传 1 至 15 的整数。其他类型省略。</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("PeriodOffset")]
                        [Validation(Required=false)]
                        public int? PeriodOffset { get; set; }

                    }

                    /// <summary>
                    /// <para>上游实例选择策略。ALL 选全部，FIRST 选第一个，LAST 选最后一个，NEAR 选不早于下游的最近一个，NEAR_LAST 选不晚于下游的最近一个。根节点用 LAST，其他上游可省略以使用默认配置。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LAST</para>
                    /// </summary>
                    [NameInMap("DependencyStrategy")]
                    [Validation(Required=false)]
                    public string DependencyStrategy { get; set; }

                    /// <summary>
                    /// <para>触发条件。逻辑表上游使用 ALL_SUCCESS（全部成功）。对允许修改触发条件的脚本上游，还可用 ALL_FAILED（全部最终失败）或 ALL_COMPLETED（全部到达终态）。省略时使用默认配置。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ALL_SUCCESS</para>
                    /// </summary>
                    [NameInMap("EdgeDependencyStrategy")]
                    [Validation(Required=false)]
                    public string EdgeDependencyStrategy { get; set; }

                    /// <summary>
                    /// <para>受该依赖影响的当前表字段名数组。手动添加依赖时省略表示影响当前表所有非分区字段，数组元素不能是空白字符串。</para>
                    /// </summary>
                    [NameInMap("EffectFields")]
                    [Validation(Required=false)]
                    public List<string> EffectFields { get; set; }

                    /// <summary>
                    /// <para>调度节点的字符串 ID。手动指定上游时填写，可取解析结果或 RootNode.NodeId。解析不到产出任务时可为空，此时须保留 AddManually=true 和非空的 NodeOutputTableName。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>n_8189818084404887553</para>
                    /// </summary>
                    [NameInMap("NodeId")]
                    [Validation(Required=false)]
                    public string NodeId { get; set; }

                    /// <summary>
                    /// <para>调度节点名称，用于展示和排查依赖。手工录入可省略，不能用节点名称代替 NodeId。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>virtual_root_node_8189818084404887552</para>
                    /// </summary>
                    [NameInMap("NodeName")]
                    [Validation(Required=false)]
                    public string NodeName { get; set; }

                    /// <summary>
                    /// <para>节点的调度输出名称。复用解析结果时保留，手动按 NodeId 关联时可省略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>virtual_root_node_8189818084404887552</para>
                    /// </summary>
                    [NameInMap("NodeOutputName")]
                    [Validation(Required=false)]
                    public string NodeOutputName { get; set; }

                    /// <summary>
                    /// <para>节点产出的表名。逻辑表节点须能确定单张表，格式为 库名.表名，不要用逗号拼接多张表。未解析出节点 ID 时必填。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps_vvp_dev.ods_payment</para>
                    /// </summary>
                    [NameInMap("NodeOutputTableName")]
                    [Validation(Required=false)]
                    public string NodeOutputTableName { get; set; }

                    /// <summary>
                    /// <para>调度系统提供的节点类型标识，随具体任务类型变化。手动关联时只需传 NodeId，无需自行填写类型。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DATA_PROCESS</para>
                    /// </summary>
                    [NameInMap("NodeType")]
                    [Validation(Required=false)]
                    public string NodeType { get; set; }

                    /// <summary>
                    /// <para>是否依赖当前表自身。手动传 true 时 NodeId 必须是本表输出节点，且不可使用 CURRENT_PERIOD。普通外部依赖可省略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("SelfDepend")]
                    [Validation(Required=false)]
                    public bool? SelfDepend { get; set; }

                    /// <summary>
                    /// <para>是否为有效依赖。保存时省略默认为 true。解析结果为 false 时先检查节点，不能仅修改标记来修复缺失的上游。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Valid")]
                    [Validation(Required=false)]
                    public bool? Valid { get; set; }

                }

            }

            /// <summary>
            /// <para>选填，省略保留，传入时全量替换。[] 清空全部来源，须同时清理字段中的来源引用。非空时每项填写 Primary 且恰有一个 true。</para>
            /// </summary>
            [NameInMap("Sources")]
            [Validation(Required=false)]
            public List<UpdateFactTableRequestCommandSources> Sources { get; set; }
            public class UpdateFactTableRequestCommandSources : TeaModel {
                /// <summary>
                /// <para>每个来源必填，表内别名不区分大小写且必须唯一。例如 src。用于 FieldLogicFragment 和 Dependencies 中的来源引用。</para>
                /// 
                /// <b>Example:</b>
                /// <para>src</para>
                /// </summary>
                [NameInMap("AliasName")]
                [Validation(Required=false)]
                public string AliasName { get; set; }

                /// <summary>
                /// <para>SourceTableType=CUSTOM_SQL 时必填，传可执行的来源查询 SQL，输出列需与字段映射一致。直接引用表时省略。</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT CAST(1 AS BIGINT) AS rpc_id, CAST(1 AS BIGINT) AS rpc_dim_id, CAST(&quot;2026-12-19 00:00:00&quot; AS TIMESTAMP) AS rpc_time, CAST(10 AS BIGINT) AS rpc_amount</para>
                /// </summary>
                [NameInMap("CustomSql")]
                [Validation(Required=false)]
                public string CustomSql { get; set; }

                /// <summary>
                /// <para>选填，来源过滤条件。来源为分区表时，按项目提交规则配置必要的分区过滤。仅作用于这一项来源。</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds = &quot;${bizdate}&quot;</para>
                /// </summary>
                [NameInMap("FilterClauses")]
                [Validation(Required=false)]
                public string FilterClauses { get; set; }

                /// <summary>
                /// <para>SourceTableType 为 PHYSICAL_TABLE 或 LOGICAL_TABLE 时必填，填写来源表全名，如库名.表名。CUSTOM_SQL 时可省略。</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_vvp_dev.ods_payment</para>
                /// </summary>
                [NameInMap("FullTableName")]
                [Validation(Required=false)]
                public string FullTableName { get; set; }

                /// <summary>
                /// <para>每个来源必填，显式传 true 或 false。非空 Sources 中必须恰有一个主来源，其余为 false。</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Primary")]
                [Validation(Required=false)]
                public bool? Primary { get; set; }

                /// <summary>
                /// <para>逻辑表有主键时，每个来源都要填写，包括唯一的主来源（Primary=true）。无主键时省略。填写当前来源中与逻辑表主键关联的字段名，不带别名，字段类型须与主键兼容。物理表和逻辑表填写来源列名，自定义 SQL 填写查询结果列名。例如主来源用 src.id、从来源用 ext.geo_id 关联时，分别填 id 和 geo_id。接口不会从 Attributes 中的 FieldLogicFragment 或 Dependencies 自动推导此值。</para>
                /// 
                /// <b>Example:</b>
                /// <para>rpc_id</para>
                /// </summary>
                [NameInMap("RefMainSourceFieldName")]
                [Validation(Required=false)]
                public string RefMainSourceFieldName { get; set; }

                /// <summary>
                /// <para>选填，当前来源的字段元数据。指定后按数组顺序保存，分区字段按出现顺序单独从 1 编号。每项都要填写 FieldName 和 DataType。</para>
                /// </summary>
                [NameInMap("SourceTableFields")]
                [Validation(Required=false)]
                public List<UpdateFactTableRequestCommandSourcesSourceTableFields> SourceTableFields { get; set; }
                public class UpdateFactTableRequestCommandSourcesSourceTableFields : TeaModel {
                    /// <summary>
                    /// <para>传入来源字段时必填，填写实际列类型，例如 BIGINT。它描述来源列，目标字段的类型请填 Attributes[].DataType。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BIGINT</para>
                    /// </summary>
                    [NameInMap("DataType")]
                    [Validation(Required=false)]
                    public string DataType { get; set; }

                    /// <summary>
                    /// <para>传入来源字段时必填，使用表或 SQL 返回的实际列名，不含来源别名。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rpc_dim_id</para>
                    /// </summary>
                    [NameInMap("FieldName")]
                    [Validation(Required=false)]
                    public string FieldName { get; set; }

                    /// <summary>
                    /// <para>选填，true 表示来源分区字段。省略按普通字段处理。此标记只作用于来源列。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsPartition")]
                    [Validation(Required=false)]
                    public bool? IsPartition { get; set; }

                }

                /// <summary>
                /// <para>每个来源必填。PHYSICAL_TABLE 为物理表，LOGICAL_TABLE 为逻辑表，CUSTOM_SQL 为自定义 SQL。前两种填 FullTableName，最后一种填 CustomSql。</para>
                /// 
                /// <b>Example:</b>
                /// <para>CUSTOM_SQL</para>
                /// </summary>
                [NameInMap("SourceTableType")]
                [Validation(Required=false)]
                public string SourceTableType { get; set; }

            }

        }

        /// <summary>
        /// <para>必填，传事实表的 ModelId，可取自 CreateFactTable 或 ListLogicalTables 的 FACT 行。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223390</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public long? ModelId { get; set; }

        /// <summary>
        /// <para>必填，操作所在的租户 ID。项目、业务板块及引用的模型必须属于该租户。后续查询和提交使用同一租户。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>选填，实际操作用户的 ID 字符串。操作后查询异步结果时，须保持操作用户一致。</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>必填，传目标项目的正整数 ID。基础模式操作生产环境，标准模式操作开发环境，无需另传 Env。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
