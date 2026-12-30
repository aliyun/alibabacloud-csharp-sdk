// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateFactTableRequest : TeaModel {
        /// <summary>
        /// <para>Required. The command passed as a JSON object. Specify at least one item to be modified. Unspecified fields retain their original values. The following example replaces all upstream dependencies. Example: {&quot;Schedule&quot;:{&quot;UpstreamNodes&quot;:[{&quot;NodeId&quot;:&quot;node_123&quot;}]}}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public UpdateFactTableRequestCommand Command { get; set; }
        public class UpdateFactTableRequestCommand : TeaModel {
            /// <summary>
            /// <para>Optional. If omitted, the fields are retained. If specified, it must be a complete and non-empty list. Omitted common fields will be deleted. Retain the ID, name, and type of system partitions. Non-partition and partition fields are numbered starting from 1 based on their relative order in the array. A fact table can have at most one primary key.</para>
            /// </summary>
            [NameInMap("Attributes")]
            [Validation(Required=false)]
            public List<UpdateFactTableRequestCommandAttributes> Attributes { get; set; }
            public class UpdateFactTableRequestCommandAttributes : TeaModel {
                /// <summary>
                /// <para>The attribute type for common fields. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>REF: Common attribute. This is the default value for new fields.</description></item>
                /// <item><description>MEASURE: Measure.</description></item>
                /// <item><description>EVENT_TIME: Event time. Supported by event and process tables.</description></item>
                /// <item><description>BIZ_PROCESS_BEGIN_TIME: Start time. Supported only by process tables.</description></item>
                /// <item><description>BIZ_PROCESS_END_TIME: End time. Supported only by process tables.</description></item>
                /// <item><description>SNAP_TIME: Snapshot time. Supported only by snapshot tables.
                /// Omit this parameter when retaining system partitions. Primary keys are identified by the PrimaryKey parameter.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>REF</para>
                /// </summary>
                [NameInMap("AttributeType")]
                [Validation(Required=false)]
                public string AttributeType { get; set; }

                /// <summary>
                /// <para>Used only for the EVENT_TIME field of process fact tables. Required when adding such a field. For existing fields, you can retain the original value. Pass the ID of an online event business process. Do not pass this parameter for other fields.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223386</para>
                /// </summary>
                [NameInMap("BizProcessId")]
                [Validation(Required=false)]
                public long? BizProcessId { get; set; }

                /// <summary>
                /// <para>Required for new fields. The data type supported by the computing engine, such as BIGINT or STRING. Can be omitted when modifying existing fields. You cannot change the data type of system partition fields.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>The list of source fields read by this field. Each item corresponds to a source alias. If specified, the list is fully replaced. Pass [] to clear it. If omitted, the original list is retained. When modifying a source alias, update the references here accordingly.</para>
                /// </summary>
                [NameInMap("Dependencies")]
                [Validation(Required=false)]
                public List<UpdateFactTableRequestCommandAttributesDependencies> Dependencies { get; set; }
                public class UpdateFactTableRequestCommandAttributesDependencies : TeaModel {
                    /// <summary>
                    /// <para>Required for each Dependencies element. The AliasName defined in Sources, such as src. Matching is case-insensitive.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>src</para>
                    /// </summary>
                    [NameInMap("AliasName")]
                    [Validation(Required=false)]
                    public string AliasName { get; set; }

                    /// <summary>
                    /// <para>Required for each Dependencies element. A non-empty array of source field names, such as [&quot;order_id&quot;,&quot;amount&quot;]. Specify the source field names without alias prefixes. Empty items are not accepted.</para>
                    /// </summary>
                    [NameInMap("FieldNames")]
                    [Validation(Required=false)]
                    public List<string> FieldNames { get; set; }

                }

                /// <summary>
                /// <para>Optional. The meaning or usage instructions of the field, applicable only to the current field. If omitted, the original value is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Primary key of the associated common dimension</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>Optional. The Chinese name of the field. If omitted when updating an existing field, the original value is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>关联普通维度</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The calculation or value retrieval expression for the target field, such as src.order_id. When referencing source fields, the alias must correspond to Sources, and the referenced fields must be listed in Dependencies. If omitted, the original expression is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>src.rpc_dim_id</para>
                /// </summary>
                [NameInMap("FieldLogicFragment")]
                [Validation(Required=false)]
                public string FieldLogicFragment { get; set; }

                /// <summary>
                /// <para>Required when modifying an existing field. The field ID from the draft details. Each ID can appear only once. Omit Id for new fields. You cannot use array subscripts or field names instead of IDs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223521</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Required for new fields. Omit for existing fields to retain the original name. Field names in the table are case-insensitive and must be unique. You cannot rename system partition fields.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rpc_dim_id</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Specifies whether the field is a partition field. System partitions must retain their original IDs and cannot be changed to common fields. Partition fields cannot be set as primary keys or associated with dimensions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Partition")]
                [Validation(Required=false)]
                public bool? Partition { get; set; }

                /// <summary>
                /// <para>Specifies whether the field is a primary key. Partition fields cannot be set as primary keys. If omitted for new fields, the default value is false. If omitted for existing fields, the original value is retained. A fact table can have at most one primary key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("PrimaryKey")]
                [Validation(Required=false)]
                public bool? PrimaryKey { get; set; }

                /// <summary>
                /// <para>Non-partition fields can be associated with dimensions. If specified, the list is fully replaced. If omitted, the original list is retained. Pass [] to remove all associations. Partition fields cannot have non-empty associations.</para>
                /// </summary>
                [NameInMap("Relations")]
                [Validation(Required=false)]
                public List<UpdateFactTableRequestCommandAttributesRelations> Relations { get; set; }
                public class UpdateFactTableRequestCommandAttributesRelations : TeaModel {
                    /// <summary>
                    /// <para>Required and cannot be empty when RelationType is set to USE_DEFAULT. Used for unmatched dimension values. Can be omitted when RelationType is set to KEEP_ORIGINAL.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-1</para>
                    /// </summary>
                    [NameInMap("DefaultValue")]
                    [Validation(Required=false)]
                    public string DefaultValue { get; set; }

                    /// <summary>
                    /// <para>Optional. The partition mapping type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>TIME_ALIGN: Aligns by time. This is the default value.</description></item>
                    /// <item><description>MAXPT_ALIGN: Uses the latest partition.
                    /// When referencing an hourly dimension, only hourly or minute tables can be aligned by time. When referencing a minute dimension, only minute tables can be aligned by time.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TIME_ALIGN</para>
                    /// </summary>
                    [NameInMap("PartitionMappingType")]
                    [Validation(Required=false)]
                    public string PartitionMappingType { get; set; }

                    /// <summary>
                    /// <para>Required for each relation. The model ID of the referenced dimension table that you have view permissions for. You can select it from the DIM results of the ListLogicalTables operation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223396</para>
                    /// </summary>
                    [NameInMap("RefDimId")]
                    [Validation(Required=false)]
                    public long? RefDimId { get; set; }

                    /// <summary>
                    /// <para>Optional. The processing method when a dimension value is not matched. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>KEEP_ORIGINAL: Retains the original value. This is the default value.</description></item>
                    /// <item><description>USE_DEFAULT: Uses the specified default value. You must also specify DefaultValue.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>USE_DEFAULT</para>
                    /// </summary>
                    [NameInMap("RelationType")]
                    [Validation(Required=false)]
                    public string RelationType { get; set; }

                    /// <summary>
                    /// <para>Required for each relation. A non-empty dimension role identifier, such as buyer. Different business roles referencing the same dimension should be named separately.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dim_c21c3ac0an</para>
                    /// </summary>
                    [NameInMap("Role")]
                    [Validation(Required=false)]
                    public string Role { get; set; }

                    /// <summary>
                    /// <para>Optional. The Chinese name of the role, such as 买家. Used for display purposes only and cannot replace Role.</para>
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
            /// <para>Optional. The business meaning. If omitted, the current description is retained. You can pass an empty string to clear it. Maximum length: 1,000 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0a edit f</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Optional. The new Chinese name. If you only modify the Chinese name, you must still retain other required parameters. Maximum length: 128 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>联调c21c3ac0af</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Optional. Updates the existing scheduling configuration as needed. Omitted sub-fields retain their original values.</para>
            /// </summary>
            [NameInMap("Schedule")]
            [Validation(Required=false)]
            public UpdateFactTableRequestCommandSchedule Schedule { get; set; }
            public class UpdateFactTableRequestCommandSchedule : TeaModel {
                /// <summary>
                /// <para>Optional. The cron expression used to adjust the run time. It must be consistent with the existing data timeliness and project scheduling rules of the logical table. For example, to run a daily table at 02:00 every day, pass 0 0 2 * * ?. This parameter can be omitted when only adjusting the resource group or upstream dependencies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 0 0 * * ?</para>
                /// </summary>
                [NameInMap("CronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>Optional. The character string ID of the scheduling resource group. Use the ID of a resource group that the current project has permissions to use. If omitted, the existing configuration is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                /// <summary>
                /// <para>Optional. When saving a draft, omitting this parameter or passing null retains the existing dependencies. Passing an empty array clears all dependencies. Passing a non-empty array fully replaces the dependencies. You can use the Data.UpstreamNodes returned by ParseLogicalTableDependency, manually configure dependencies by NodeId, or merge manual configurations with parsed results. When submitting, at least one valid upstream node for the current period (DependencyPeriod.DependencyPeriodType=CURRENT_PERIOD) is required. Configuring only cross-period dependencies may cause submission to fail with the error code NONE_DEPENDENCY. If there is no business upstream node for the current period and Data.RootNode is available, you can add it to the array as a current-period dependency while retaining the required cross-period nodes. The project root node can only use CURRENT_PERIOD.</para>
                /// </summary>
                [NameInMap("UpstreamNodes")]
                [Validation(Required=false)]
                public List<UpdateFactTableRequestCommandScheduleUpstreamNodes> UpstreamNodes { get; set; }
                public class UpdateFactTableRequestCommandScheduleUpstreamNodes : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to manually supplement the output task. When this parameter is set to true and NodeId is missing, the source table name is retained and the upstream node must be verified. This parameter can be omitted when manually associating a node by a known NodeId.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AddManually")]
                    [Validation(Required=false)]
                    public bool? AddManually { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the dependency is obtained through automatic parsing. Retain the original value when reusing results. This parameter can be omitted when manually specifying NodeId, and the default value is false. If NodeId is not provided, the default value is true.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AutoParse")]
                    [Validation(Required=false)]
                    public bool? AutoParse { get; set; }

                    /// <summary>
                    /// <para>The business type of the node. SCRIPT indicates a script node, and LOGICAL_TABLE indicates a logical table node. This parameter can be omitted when manually specifying NodeId. If specified, it must match the actual type of the node.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SCRIPT</para>
                    /// </summary>
                    [NameInMap("BizType")]
                    [Validation(Required=false)]
                    public string BizType { get; set; }

                    /// <summary>
                    /// <para>The array of upstream field names that the node depends on. This can be an empty array if the dependency is only on the table. When specified, field names cannot be blank.</para>
                    /// </summary>
                    [NameInMap("DependFields")]
                    [Validation(Required=false)]
                    public List<string> DependFields { get; set; }

                    /// <summary>
                    /// <para>The scheduling period of the upstream instance that the node depends on. If omitted, it is populated based on the scheduling configuration. If specified, DependencyPeriodType must be provided. A manual self-dependency cannot point to the current period.</para>
                    /// </summary>
                    [NameInMap("DependencyPeriod")]
                    [Validation(Required=false)]
                    public UpdateFactTableRequestCommandScheduleUpstreamNodesDependencyPeriod DependencyPeriod { get; set; }
                    public class UpdateFactTableRequestCommandScheduleUpstreamNodesDependencyPeriod : TeaModel {
                        /// <summary>
                        /// <para>Required when DependencyPeriod is provided. CURRENT_PERIOD indicates the current day. LAST_PERIOD indicates the previous day. LAST_N_PERIOD indicates the previous N days. LAST_24_HOUR indicates the 24 hours before the current scheduled run time. CURRENT_PERIOD cannot be selected for self-dependencies. The project root node uses CURRENT_PERIOD.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>CURRENT_PERIOD</para>
                        /// </summary>
                        [NameInMap("DependencyPeriodType")]
                        [Validation(Required=false)]
                        public string DependencyPeriodType { get; set; }

                        /// <summary>
                        /// <para>Required when DependencyPeriodType is LAST_N_PERIOD. Pass the offset in days. For example, 3 indicates an offset of 3 days backward. To align with the product console, we recommend passing an integer from 1 to 15. This parameter can be omitted for other types.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("PeriodOffset")]
                        [Validation(Required=false)]
                        public int? PeriodOffset { get; set; }

                    }

                    /// <summary>
                    /// <para>The selection policy for upstream instances. ALL selects all instances. FIRST selects the first instance. LAST selects the last instance. NEAR selects the nearest instance that is not earlier than the downstream instance. NEAR_LAST selects the nearest instance that is not later than the downstream instance. Use LAST for the root node. This parameter can be omitted for other upstream nodes to use the default configurations.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LAST</para>
                    /// </summary>
                    [NameInMap("DependencyStrategy")]
                    [Validation(Required=false)]
                    public string DependencyStrategy { get; set; }

                    /// <summary>
                    /// <para>The trigger condition. Use ALL_SUCCESS (all successful) for logical table upstream nodes. For script upstream nodes that allow modifying the trigger condition, ALL_FAILED (all ultimately failed) or ALL_COMPLETED (all reached the desired state) are also available. If omitted, the default configurations are used.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ALL_SUCCESS</para>
                    /// </summary>
                    [NameInMap("EdgeDependencyStrategy")]
                    [Validation(Required=false)]
                    public string EdgeDependencyStrategy { get; set; }

                    /// <summary>
                    /// <para>The array of current table field names affected by this dependency. When manually adding a dependency, omitting this parameter indicates that all non-partition fields of the current table are affected. Array elements cannot be blank strings.</para>
                    /// </summary>
                    [NameInMap("EffectFields")]
                    [Validation(Required=false)]
                    public List<string> EffectFields { get; set; }

                    /// <summary>
                    /// <para>The string ID of the scheduling node. Specify this parameter when manually configuring an upstream node. You can use the parsed result or RootNode.NodeId. This parameter can be empty if the output task cannot be parsed. In this case, you must retain AddManually=true and a non-empty NodeOutputTableName.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>n_8189818084404887553</para>
                    /// </summary>
                    [NameInMap("NodeId")]
                    [Validation(Required=false)]
                    public string NodeId { get; set; }

                    /// <summary>
                    /// <para>The name of the scheduling node, used for display and dependency troubleshooting. This parameter can be omitted for manual entry. You cannot use the node name to replace NodeId.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>virtual_root_node_8189818084404887552</para>
                    /// </summary>
                    [NameInMap("NodeName")]
                    [Validation(Required=false)]
                    public string NodeName { get; set; }

                    /// <summary>
                    /// <para>The scheduling output name of the node. Retain this parameter when reusing parsed results. It can be omitted when manually associating a node by NodeId.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>virtual_root_node_8189818084404887552</para>
                    /// </summary>
                    [NameInMap("NodeOutputName")]
                    [Validation(Required=false)]
                    public string NodeOutputName { get; set; }

                    /// <summary>
                    /// <para>The name of the table generated by the node. For a logical table node, a single table must be identified in the format of database_name.table_name. Do not concatenate multiple tables with commas. This parameter is required when the node ID is not parsed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps_vvp_dev.ods_payment</para>
                    /// </summary>
                    [NameInMap("NodeOutputTableName")]
                    [Validation(Required=false)]
                    public string NodeOutputTableName { get; set; }

                    /// <summary>
                    /// <para>The node type identifier provided by the scheduling system, which varies with the specific task type. When manually associating a node, you only need to pass NodeId. You do not need to specify the type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DATA_PROCESS</para>
                    /// </summary>
                    [NameInMap("NodeType")]
                    [Validation(Required=false)]
                    public string NodeType { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the node depends on the current table itself. When manually passing true, NodeId must be the output node of the current table, and CURRENT_PERIOD cannot be used. This parameter can be omitted for regular external dependencies.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("SelfDepend")]
                    [Validation(Required=false)]
                    public bool? SelfDepend { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the dependency is valid. If omitted during saving, the default value is true. If the parsing result is false, check the node first. You cannot fix a missing upstream node by simply modifying this flag.</para>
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
            /// <para>Optional. If omitted, the existing value is retained. If provided, it fully replaces the existing value. An empty array clears all sources, and you must also clear source references in fields. If the array is not empty, each item must specify Primary, and exactly one item must be set to true.</para>
            /// </summary>
            [NameInMap("Sources")]
            [Validation(Required=false)]
            public List<UpdateFactTableRequestCommandSources> Sources { get; set; }
            public class UpdateFactTableRequestCommandSources : TeaModel {
                /// <summary>
                /// <para>Required for each source. The alias is case-insensitive and must be unique within the table, such as src. It is used for source references in FieldLogicFragment and Dependencies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>src</para>
                /// </summary>
                [NameInMap("AliasName")]
                [Validation(Required=false)]
                public string AliasName { get; set; }

                /// <summary>
                /// <para>Required when SourceTableType is CUSTOM_SQL. Pass an executable source query SQL statement. The output columns must match the field mapping. This parameter can be omitted when a table is directly referenced.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT CAST(1 AS BIGINT) AS rpc_id, CAST(1 AS BIGINT) AS rpc_dim_id, CAST(&quot;2026-12-19 00:00:00&quot; AS TIMESTAMP) AS rpc_time, CAST(10 AS BIGINT) AS rpc_amount</para>
                /// </summary>
                [NameInMap("CustomSql")]
                [Validation(Required=false)]
                public string CustomSql { get; set; }

                /// <summary>
                /// <para>Optional. The filter conditions for the source. If the source is a partitioned table, configure the necessary partition filters according to the project submission rules. This applies only to this specific source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds = &quot;${bizdate}&quot;</para>
                /// </summary>
                [NameInMap("FilterClauses")]
                [Validation(Required=false)]
                public string FilterClauses { get; set; }

                /// <summary>
                /// <para>Required when SourceTableType is PHYSICAL_TABLE or LOGICAL_TABLE. Specify the full name of the source table, such as database_name.table_name. This parameter can be omitted when SourceTableType is CUSTOM_SQL.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_vvp_dev.ods_payment</para>
                /// </summary>
                [NameInMap("FullTableName")]
                [Validation(Required=false)]
                public string FullTableName { get; set; }

                /// <summary>
                /// <para>Required for each source. Explicitly pass true or false. In a non-empty Sources array, exactly one primary source must exist, and the rest must be set to false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Primary")]
                [Validation(Required=false)]
                public bool? Primary { get; set; }

                /// <summary>
                /// <para>When a secondary source needs to reference a field from the primary source, specify the name of the referenced primary source field. This parameter can be omitted for the primary source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rpc_id</para>
                /// </summary>
                [NameInMap("RefMainSourceFieldName")]
                [Validation(Required=false)]
                public string RefMainSourceFieldName { get; set; }

                /// <summary>
                /// <para>Optional. The field metadata of the current source. If specified, the fields are saved in the array order. Partition fields are numbered separately starting from 1 based on their order of appearance. Each item must include FieldName and DataType.</para>
                /// </summary>
                [NameInMap("SourceTableFields")]
                [Validation(Required=false)]
                public List<UpdateFactTableRequestCommandSourcesSourceTableFields> SourceTableFields { get; set; }
                public class UpdateFactTableRequestCommandSourcesSourceTableFields : TeaModel {
                    /// <summary>
                    /// <para>Required when passing source fields. Specify the actual column type, such as BIGINT. This describes the source column. For the target field type, specify Attributes[].DataType.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BIGINT</para>
                    /// </summary>
                    [NameInMap("DataType")]
                    [Validation(Required=false)]
                    public string DataType { get; set; }

                    /// <summary>
                    /// <para>Required when passing source fields. Use the actual column name returned by the table or SQL statement, excluding the source alias.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rpc_dim_id</para>
                    /// </summary>
                    [NameInMap("FieldName")]
                    [Validation(Required=false)]
                    public string FieldName { get; set; }

                    /// <summary>
                    /// <para>Optional. Specifies whether the field is a source partition field. A value of true indicates a partition field. If omitted, the field is processed as a regular field. This flag applies only to source columns.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsPartition")]
                    [Validation(Required=false)]
                    public bool? IsPartition { get; set; }

                }

                /// <summary>
                /// <para>Required for each source. PHYSICAL_TABLE indicates a physical table, LOGICAL_TABLE indicates a logical table, and CUSTOM_SQL indicates custom SQL. For the first two types, specify FullTableName. For the last type, specify CustomSql.</para>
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
        /// <para>Required. The model ID of the fact table. You can obtain this value from the CreateFactTable operation or the FACT row in the response of the ListLogicalTables operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223390</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public long? ModelId { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The positive integer ID of the target project. In Basic mode, operations are performed in the production environment. In Standard mode, operations are performed in the development environment. You do not need to specify the Env parameter.</para>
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
