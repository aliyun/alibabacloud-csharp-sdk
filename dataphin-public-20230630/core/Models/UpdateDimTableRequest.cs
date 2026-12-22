// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateDimTableRequest : TeaModel {
        /// <summary>
        /// <para>Required. Pass as a JSON object. Specify at least one item to be modified. Unpassed fields retain their original values. Example: {&quot;Description&quot;:&quot;Basic customer information&quot;}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public UpdateDimTableRequestCommand Command { get; set; }
        public class UpdateDimTableRequestCommand : TeaModel {
            /// <summary>
            /// <para>Optional. If omitted, the fields are retained. If passed, it must be a complete non-empty list, and omitted common fields will be deleted. Retain the ID, name, and type of the system partition. Non-partition and partition fields are numbered starting from 1 according to their relative order in the array. For common dimensions, you must pass the Id of the original primary key field. The system retains the primary key based on the Id, and you cannot change or add primary keys. Cannot be passed for virtual dimensions.</para>
            /// </summary>
            [NameInMap("Attributes")]
            [Validation(Required=false)]
            public List<UpdateDimTableRequestCommandAttributes> Attributes { get; set; }
            public class UpdateDimTableRequestCommandAttributes : TeaModel {
                /// <summary>
                /// <para>Required for new fields. The data type supported by the computing engine, such as BIGINT or STRING. Can be omitted when modifying an existing field. You cannot change the data type of a system partition field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BIGINT</para>
                /// </summary>
                [NameInMap("DataType")]
                [Validation(Required=false)]
                public string DataType { get; set; }

                /// <summary>
                /// <para>The list of source fields read by this field. Each item corresponds to a source alias. If passed, it fully replaces the existing list. Pass [] to clear it. If omitted, the existing list is retained. When modifying a source alias, synchronously update the references here.</para>
                /// </summary>
                [NameInMap("Dependencies")]
                [Validation(Required=false)]
                public List<UpdateDimTableRequestCommandAttributesDependencies> Dependencies { get; set; }
                public class UpdateDimTableRequestCommandAttributesDependencies : TeaModel {
                    /// <summary>
                    /// <para>Required for each Dependencies element. The AliasName defined in Sources, such as src. Case-insensitive when matching.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>src</para>
                    /// </summary>
                    [NameInMap("AliasName")]
                    [Validation(Required=false)]
                    public string AliasName { get; set; }

                    /// <summary>
                    /// <para>Required for each Dependencies element. A non-empty array of source field names, such as [&quot;order_id&quot;,&quot;amount&quot;]. Specify the source field names without the alias prefix. Empty items are not accepted.</para>
                    /// </summary>
                    [NameInMap("FieldNames")]
                    [Validation(Required=false)]
                    public List<string> FieldNames { get; set; }

                }

                /// <summary>
                /// <para>Optional. The meaning or usage instructions of the field, which applies only to the current field. If omitted, the original value is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Common dimension primary key</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>Optional. The Chinese name of the field. If omitted when updating an existing field, the original value is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aon_primary key</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The calculation or value retrieval expression of the target field, such as src.order_id. When referencing source fields, the alias must correspond to Sources, and the used fields must be listed in Dependencies. If omitted, the original expression is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>src.rpc_id</para>
                /// </summary>
                [NameInMap("FieldLogicFragment")]
                [Validation(Required=false)]
                public string FieldLogicFragment { get; set; }

                /// <summary>
                /// <para>Required when modifying an existing field. The field ID in the draft details. Each ID can appear only once. Omit Id for new fields. You cannot use array indexes or field names instead of IDs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223397</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>Required for new fields. Omit for existing fields to keep the original name. Field names in the table are case-insensitive and must be unique. You cannot rename system partition fields.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0aon_id</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Specifies whether the field is a partition field. The original ID of a system partition must be retained and cannot be changed to a common field. Partition fields cannot be set as primary keys or associated dimensions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Partition")]
                [Validation(Required=false)]
                public bool? Partition { get; set; }

                /// <summary>
                /// <para>Non-partition fields can be associated with dimensions. If passed, it fully replaces the existing associations. If omitted, the existing associations are retained. Pass [] to remove all associations. Non-empty associations cannot be passed for partition fields.</para>
                /// </summary>
                [NameInMap("Relations")]
                [Validation(Required=false)]
                public List<UpdateDimTableRequestCommandAttributesRelations> Relations { get; set; }
                public class UpdateDimTableRequestCommandAttributesRelations : TeaModel {
                    /// <summary>
                    /// <para>Required and cannot be empty when RelationType is USE_DEFAULT. Used for unmatched dimension values. Can be omitted when RelationType is KEEP_ORIGINAL.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>-1</para>
                    /// </summary>
                    [NameInMap("DefaultValue")]
                    [Validation(Required=false)]
                    public string DefaultValue { get; set; }

                    /// <summary>
                    /// <para>Optional. TIME_ALIGN aligns by time and is the default. MAXPT_ALIGN uses the latest partition. When referencing an hourly dimension, only hourly or minute tables can be aligned by time. When referencing a minute dimension, only minute tables can be aligned by time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TIME_ALIGN</para>
                    /// </summary>
                    [NameInMap("PartitionMappingType")]
                    [Validation(Required=false)]
                    public string PartitionMappingType { get; set; }

                    /// <summary>
                    /// <para>Required for each relation. The ModelId of the referenced dimension table that you have view permissions for. You can select it from the DIM results of ListLogicalTables.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223501</para>
                    /// </summary>
                    [NameInMap("RefDimId")]
                    [Validation(Required=false)]
                    public long? RefDimId { get; set; }

                    /// <summary>
                    /// <para>Optional. The processing method when a dimension value is not matched. KEEP_ORIGINAL retains the original value and is the default. USE_DEFAULT uses the specified default value, and DefaultValue must be passed at the same time.</para>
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
                    /// <para>dim_c21c3ac0ae</para>
                    /// </summary>
                    [NameInMap("Role")]
                    [Validation(Required=false)]
                    public string Role { get; set; }

                    /// <summary>
                    /// <para>Optional. The Chinese name of the role, such as buyer. Used for display purposes and cannot replace Role.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Update c21c3ac0ae</para>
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
            /// <para>c21c3ac0a edit n</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Optional. The new Chinese name. If you only modify the Chinese name, you must still retain other required parameters. Maximum length: 128 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Integration testing c21c3ac0an</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Optional. Updates the existing schedule configuration as needed. Omitted sub-fields retain their original values. Do not specify this parameter for virtual dimensions.</para>
            /// </summary>
            [NameInMap("Schedule")]
            [Validation(Required=false)]
            public UpdateDimTableRequestCommandSchedule Schedule { get; set; }
            public class UpdateDimTableRequestCommandSchedule : TeaModel {
                /// <summary>
                /// <para>Optional. The Cron expression used when adjusting the run time. It must be consistent with the existing data timeliness and project scheduling rules of the logical table. For example, to run a daily table at 2:00 AM every day, specify 0 0 2 * * ?. Omit this parameter when only adjusting the resource group or upstream dependencies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 0 0 * * ?</para>
                /// </summary>
                [NameInMap("CronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>Optional. The ID string of the scheduling resource group. Use the ID of a resource group that the current project has permission to use. If omitted, the existing configuration is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                /// <summary>
                /// <para>Optional. When saving a draft, omit or pass null to retain existing dependencies, pass an empty array to clear all dependencies, or pass a non-empty array to replace all dependencies. You can use the Data.UpstreamNodes returned by ParseLogicalTableDependency, manually configure by NodeId, or merge with the parsing results. When submitting, at least one valid current-period upstream node is required, where DependencyPeriod.DependencyPeriodType is CURRENT_PERIOD. Configuring only cross-period dependencies may cause submission to fail with the error code NONE_DEPENDENCY. If there is no current-period business upstream and Data.RootNode is available, you can add it to the array as a current-period dependency and retain the required cross-period nodes. The project root node can only use CURRENT_PERIOD.</para>
                /// </summary>
                [NameInMap("UpstreamNodes")]
                [Validation(Required=false)]
                public List<UpdateDimTableRequestCommandScheduleUpstreamNodes> UpstreamNodes { get; set; }
                public class UpdateDimTableRequestCommandScheduleUpstreamNodes : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to manually supplement the output task. When set to true and NodeId is missing, the source table name is retained and the upstream node must be verified. This can be omitted when manually associating with a known NodeId.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AddManually")]
                    [Validation(Required=false)]
                    public bool? AddManually { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the dependency is obtained through automatic parsing. Retain the original value when reusing results. This can be omitted when manually specifying NodeId, and defaults to false. If NodeId is not provided, it defaults to true.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("AutoParse")]
                    [Validation(Required=false)]
                    public bool? AutoParse { get; set; }

                    /// <summary>
                    /// <para>The business type of the node. Valid values: SCRIPT for script nodes and LOGICAL_TABLE for logical table nodes. This can be omitted when manually specifying NodeId. If specified, it must match the actual type of the node.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SCRIPT</para>
                    /// </summary>
                    [NameInMap("BizType")]
                    [Validation(Required=false)]
                    public string BizType { get; set; }

                    /// <summary>
                    /// <para>The array of dependent upstream field names. This can be an empty array if the dependency is only on the table. When specified, field names cannot be blank.</para>
                    /// </summary>
                    [NameInMap("DependFields")]
                    [Validation(Required=false)]
                    public List<string> DependFields { get; set; }

                    /// <summary>
                    /// <para>The scheduling period of the dependent upstream instance. If omitted, it is populated based on the schedule configuration. When specified, DependencyPeriodType must be provided. Manual self-dependencies cannot point to the current period.</para>
                    /// </summary>
                    [NameInMap("DependencyPeriod")]
                    [Validation(Required=false)]
                    public UpdateDimTableRequestCommandScheduleUpstreamNodesDependencyPeriod DependencyPeriod { get; set; }
                    public class UpdateDimTableRequestCommandScheduleUpstreamNodesDependencyPeriod : TeaModel {
                        /// <summary>
                        /// <para>Required when DependencyPeriod is provided. Valid values: CURRENT_PERIOD for the current day, LAST_PERIOD for the previous day, LAST_N_PERIOD for the previous N days, and LAST_24_HOUR for the 24 hours before the current scheduled run time. CURRENT_PERIOD cannot be selected for self-dependencies. The project root node uses CURRENT_PERIOD.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>CURRENT_PERIOD</para>
                        /// </summary>
                        [NameInMap("DependencyPeriodType")]
                        [Validation(Required=false)]
                        public string DependencyPeriodType { get; set; }

                        /// <summary>
                        /// <para>Required when DependencyPeriodType is LAST_N_PERIOD. Specify the offset in days. For example, 3 indicates an offset of 3 days backward. To align with the product console, specify an integer from 1 to 15. Omit this parameter for other types.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1</para>
                        /// </summary>
                        [NameInMap("PeriodOffset")]
                        [Validation(Required=false)]
                        public int? PeriodOffset { get; set; }

                    }

                    /// <summary>
                    /// <para>The selection policy for upstream instances. Valid values: ALL, FIRST, LAST, NEAR, and NEAR_LAST. ALL selects all instances. FIRST selects the first instance. LAST selects the last instance. NEAR selects the nearest instance not earlier than the downstream node. NEAR_LAST selects the nearest instance not later than the downstream node. Use LAST for the root node. For other upstream nodes, this can be omitted to use the default configurations.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LAST</para>
                    /// </summary>
                    [NameInMap("DependencyStrategy")]
                    [Validation(Required=false)]
                    public string DependencyStrategy { get; set; }

                    /// <summary>
                    /// <para>The trigger condition. Use ALL_SUCCESS for logical table upstream nodes, which means all instances are successful. For script upstream nodes that allow modifying the conditional trigger, the available options also include ALL_FAILED, which means all instances ultimately failed, or ALL_COMPLETED, which means all instances reached the desired state. If omitted, the default configuration is used.</para>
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
                    /// <para>The string ID of the scheduling node. Specify this when manually configuring upstream nodes. You can use the parsing result or RootNode.NodeId. This can be empty if the output task cannot be parsed. In this case, you must retain AddManually as true and provide a non-empty NodeOutputTableName.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>n_8189818084404887553</para>
                    /// </summary>
                    [NameInMap("NodeId")]
                    [Validation(Required=false)]
                    public string NodeId { get; set; }

                    /// <summary>
                    /// <para>The name of the scheduling node, used for display and dependency troubleshooting. This can be omitted for manual entry. You cannot use the node name to replace NodeId.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>virtual_root_node_8189818084404887552</para>
                    /// </summary>
                    [NameInMap("NodeName")]
                    [Validation(Required=false)]
                    public string NodeName { get; set; }

                    /// <summary>
                    /// <para>The scheduling output name of the node. Retain this when reusing parsing results. It can be omitted when manually associating by NodeId.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>virtual_root_node_8189818084404887552</para>
                    /// </summary>
                    [NameInMap("NodeOutputName")]
                    [Validation(Required=false)]
                    public string NodeOutputName { get; set; }

                    /// <summary>
                    /// <para>The name of the table produced by the node. For logical table nodes, a single table must be identified in the format of database_name.table_name. Do not concatenate multiple tables with commas. This is required when the node ID is not parsed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps_vvp_dev.ods_payment</para>
                    /// </summary>
                    [NameInMap("NodeOutputTableName")]
                    [Validation(Required=false)]
                    public string NodeOutputTableName { get; set; }

                    /// <summary>
                    /// <para>The node type identifier provided by the scheduling system, which varies with the specific task type. When manually associating nodes, you only need to pass NodeId and do not need to specify the type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DATA_PROCESS</para>
                    /// </summary>
                    [NameInMap("NodeType")]
                    [Validation(Required=false)]
                    public string NodeType { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to depend on the current table itself. When manually set to true, NodeId must be the output node of the current table, and CURRENT_PERIOD cannot be used. This can be omitted for regular external dependencies.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("SelfDepend")]
                    [Validation(Required=false)]
                    public bool? SelfDepend { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the dependency is valid. If omitted during saving, it defaults to true. If the parsing result is false, check the node first. You cannot fix missing upstream nodes by merely modifying this flag.</para>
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
            /// <para>Optional. Omit to retain the existing value, or provide an array to replace all sources. An empty array clears all sources, and you must also clear source references in fields. If the array is not empty, specify the Primary property for each item and ensure exactly one is set to true. Do not specify this parameter for virtual dimensions.</para>
            /// </summary>
            [NameInMap("Sources")]
            [Validation(Required=false)]
            public List<UpdateDimTableRequestCommandSources> Sources { get; set; }
            public class UpdateDimTableRequestCommandSources : TeaModel {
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
                /// <para>Required when SourceTableType is CUSTOM_SQL. Provide an executable source query SQL statement. The output columns must match the field mappings. Omit this parameter when directly referencing a table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT CAST(1 AS BIGINT) AS rpc_id</para>
                /// </summary>
                [NameInMap("CustomSql")]
                [Validation(Required=false)]
                public string CustomSql { get; set; }

                /// <summary>
                /// <para>Optional. The filter conditions for the source. If the source is a partitioned table, configure the necessary partition filters according to the project submission rules. This applies only to the current source.</para>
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
                /// <para>Required for each source. Explicitly set to true or false. In a non-empty Sources array, exactly one source must be the primary source, and the rest must be set to false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Primary")]
                [Validation(Required=false)]
                public bool? Primary { get; set; }

                /// <summary>
                /// <para>The name of the referenced primary source field when a secondary source needs to reference a field from the primary source. This can be omitted for the primary source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rpc_id</para>
                /// </summary>
                [NameInMap("RefMainSourceFieldName")]
                [Validation(Required=false)]
                public string RefMainSourceFieldName { get; set; }

                /// <summary>
                /// <para>Optional. The field metadata for the current source. If specified, the fields are saved in the order of the array. Partition fields are numbered separately starting from 1 based on their order of appearance. You must specify FieldName and DataType for each item.</para>
                /// </summary>
                [NameInMap("SourceTableFields")]
                [Validation(Required=false)]
                public List<UpdateDimTableRequestCommandSourcesSourceTableFields> SourceTableFields { get; set; }
                public class UpdateDimTableRequestCommandSourcesSourceTableFields : TeaModel {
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
                    /// <para>rpc_id</para>
                    /// </summary>
                    [NameInMap("FieldName")]
                    [Validation(Required=false)]
                    public string FieldName { get; set; }

                    /// <summary>
                    /// <para>Optional. Specifies whether the field is a source partition field. A value of true indicates a partition field. If omitted, the field is treated as a regular field. This flag applies only to source columns.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsPartition")]
                    [Validation(Required=false)]
                    public bool? IsPartition { get; set; }

                }

                /// <summary>
                /// <para>Required for each source. Valid values: PHYSICAL_TABLE for physical tables, LOGICAL_TABLE for logical tables, and CUSTOM_SQL for custom SQL statements. For the first two types, specify FullTableName. For the last type, specify CustomSql.</para>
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
        /// <para>Required. The ModelId of the dimension table. You can obtain it from the DIM row in the response of CreateDimTable or ListLogicalTables.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223396</para>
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
        /// <para>Required. The positive integer ID of the target project. In basic mode, operations are performed in the production environment. In standard mode, operations are performed in the development environment. You do not need to pass Env.</para>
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
