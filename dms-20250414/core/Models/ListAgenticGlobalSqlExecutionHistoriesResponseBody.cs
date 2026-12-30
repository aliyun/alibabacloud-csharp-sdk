// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class ListAgenticGlobalSqlExecutionHistoriesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of SQL execution history.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListAgenticGlobalSqlExecutionHistoriesResponseBodyData> Data { get; set; }
        public class ListAgenticGlobalSqlExecutionHistoriesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the actor. A user ID starts with usr_, and an agent ID starts with agt_.</para>
            /// 
            /// <b>Example:</b>
            /// <para>usr_10001</para>
            /// </summary>
            [NameInMap("ActorId")]
            [Validation(Required=false)]
            public string ActorId { get; set; }

            /// <summary>
            /// <para>The name of the actor.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-user</para>
            /// </summary>
            [NameInMap("ActorName")]
            [Validation(Required=false)]
            public string ActorName { get; set; }

            /// <summary>
            /// <para>The type of the actor. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>HUMAN: User.</description></item>
            /// <item><description>AGENT: Agent.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>HUMAN</para>
            /// </summary>
            [NameInMap("ActorType")]
            [Validation(Required=false)]
            public string ActorType { get; set; }

            /// <summary>
            /// <para>The number of affected rows.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AffectedRows")]
            [Validation(Required=false)]
            public long? AffectedRows { get; set; }

            /// <summary>
            /// <para>The ID of the user to which the agent belongs. The ID starts with usr_.</para>
            /// 
            /// <b>Example:</b>
            /// <para>usr_10001</para>
            /// </summary>
            [NameInMap("AgentOwnerId")]
            [Validation(Required=false)]
            public string AgentOwnerId { get; set; }

            /// <summary>
            /// <para>The API ID of the data service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>api-hzkp1dtxxxxxx</para>
            /// </summary>
            [NameInMap("ApiId")]
            [Validation(Required=false)]
            public string ApiId { get; set; }

            /// <summary>
            /// <para>The name of the data service API.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user_test_api</para>
            /// </summary>
            [NameInMap("ApiName")]
            [Validation(Required=false)]
            public string ApiName { get; set; }

            /// <summary>
            /// <para>The catalog UUID to which the current execution belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mc-HZ-OfjcNc2z***</para>
            /// </summary>
            [NameInMap("CatalogUuid")]
            [Validation(Required=false)]
            public string CatalogUuid { get; set; }

            /// <summary>
            /// <para>The IP address of the client that initiates the execution, excluding the port. This parameter is empty in workflow scenarios or when it is not recorded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>203.0.113.10</para>
            /// </summary>
            [NameInMap("ClientIp")]
            [Validation(Required=false)]
            public string ClientIp { get; set; }

            /// <summary>
            /// <para>The execution duration of the SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("Cost")]
            [Validation(Required=false)]
            public long? Cost { get; set; }

            /// <summary>
            /// <para>The search name of the database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo_db</para>
            /// </summary>
            [NameInMap("DatabaseSearchName")]
            [Validation(Required=false)]
            public string DatabaseSearchName { get; set; }

            /// <summary>
            /// <para>The database UUID to which the current execution belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>md-HZ-fp9K7r***</para>
            /// </summary>
            [NameInMap("DatabaseUuid")]
            [Validation(Required=false)]
            public string DatabaseUuid { get; set; }

            /// <summary>
            /// <para>The error message returned when the execution fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>syntax error</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public string Error { get; set; }

            /// <summary>
            /// <para>The actually executed SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT 1</para>
            /// </summary>
            [NameInMap("ExecutedSql")]
            [Validation(Required=false)]
            public string ExecutedSql { get; set; }

            /// <summary>
            /// <para>The execution status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>SUCCESS: The execution succeeded.</description></item>
            /// <item><description>FAILED: The execution failed.</description></item>
            /// <item><description>BLOCKED: The execution was blocked or not actually executed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("ExecutionStatus")]
            [Validation(Required=false)]
            public string ExecutionStatus { get; set; }

            /// <summary>
            /// <para>The network type of the client for the current execution. Valid values: public, private, and internal. This parameter is empty when it is not recorded or cannot be identified. It is not inferred based on the client IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>public</para>
            /// </summary>
            [NameInMap("NetworkType")]
            [Validation(Required=false)]
            public string NetworkType { get; set; }

            /// <summary>
            /// <para>The original SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT 1</para>
            /// </summary>
            [NameInMap("OriginalSql")]
            [Validation(Required=false)]
            public string OriginalSql { get; set; }

            /// <summary>
            /// <para>Indicates whether the current SQL statement involves protected objects. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: The statement involves sensitive data.</description></item>
            /// <item><description>false: The statement explicitly does not involve sensitive data.
            /// If this parameter is empty, it indicates that no authentication snapshot was available at the time or this field was not recorded in the history. An empty value cannot be considered as not involving sensitive data. Regular row-level authorization is not considered as involving sensitive data.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("ProtectedObjectInvolved")]
            [Validation(Required=false)]
            public bool? ProtectedObjectInvolved { get; set; }

            /// <summary>
            /// <para>The snapshot of protected objects at the time of the current execution, including sensitive columns and protected rows. This parameter is empty when no disposal list is available for auditing. If a list is available but no protected objects exist, Columns and Rows are empty arrays.</para>
            /// </summary>
            [NameInMap("ProtectedObjects")]
            [Validation(Required=false)]
            public ListAgenticGlobalSqlExecutionHistoriesResponseBodyDataProtectedObjects ProtectedObjects { get; set; }
            public class ListAgenticGlobalSqlExecutionHistoriesResponseBodyDataProtectedObjects : TeaModel {
                /// <summary>
                /// <para>The snapshot of sensitive columns referenced by the current SQL statement. If AppliedMaskAlgoId is sys_none, it indicates that the statement involves sensitive data but was returned in plaintext based on the authorization at the time.</para>
                /// </summary>
                [NameInMap("Columns")]
                [Validation(Required=false)]
                public List<ListAgenticGlobalSqlExecutionHistoriesResponseBodyDataProtectedObjectsColumns> Columns { get; set; }
                public class ListAgenticGlobalSqlExecutionHistoriesResponseBodyDataProtectedObjectsColumns : TeaModel {
                    /// <summary>
                    /// <para>The ID of the masking algorithm that took effect at the time. A value of sys_none indicates that plaintext was returned.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sys_none</para>
                    /// </summary>
                    [NameInMap("AppliedMaskAlgoId")]
                    [Validation(Required=false)]
                    public string AppliedMaskAlgoId { get; set; }

                    /// <summary>
                    /// <para>The name of the masking algorithm that took effect at the time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Plaintext</para>
                    /// </summary>
                    [NameInMap("AppliedMaskAlgoName")]
                    [Validation(Required=false)]
                    public string AppliedMaskAlgoName { get; set; }

                    /// <summary>
                    /// <para>The parameters of the masking algorithm that took effect at the time. The algorithm name and parameters use the values at the time of execution. Subsequent changes to the dictionary do not affect the historical display.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;maskStr&quot;:&quot;******&quot;}</para>
                    /// </summary>
                    [NameInMap("AppliedMaskFuncParams")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> AppliedMaskFuncParams { get; set; }

                    /// <summary>
                    /// <para>The masking timing that took effect at the time. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>PRE_QUERY: The source did not return plaintext.</description></item>
                    /// <item><description>POST_QUERY: Masking was performed after the data was loaded into memory.</description></item>
                    /// <item><description>PLAINTEXT: Plaintext was returned.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PLAINTEXT</para>
                    /// </summary>
                    [NameInMap("AppliedMode")]
                    [Validation(Required=false)]
                    public string AppliedMode { get; set; }

                    /// <summary>
                    /// <para>The reason why the current masking algorithm took effect, such as UNAUTHORIZED_BASELINE or READ_GRANT_OVERRIDE. An empty value indicates that read permissions were not evaluated for the current execution, which does not mean that no permissions were granted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>READ_GRANT_OVERRIDE</para>
                    /// </summary>
                    [NameInMap("AppliedReason")]
                    [Validation(Required=false)]
                    public string AppliedReason { get; set; }

                    /// <summary>
                    /// <para>The catalog UUID to which the sensitive column belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mc-HZ-OfjcNc2z***</para>
                    /// </summary>
                    [NameInMap("CatalogUuid")]
                    [Validation(Required=false)]
                    public string CatalogUuid { get; set; }

                    /// <summary>
                    /// <para>The name of the sensitive column.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>phone</para>
                    /// </summary>
                    [NameInMap("ColumnName")]
                    [Validation(Required=false)]
                    public string ColumnName { get; set; }

                    /// <summary>
                    /// <para>The database UUID to which the sensitive column belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>md-HZ-fp9K7r***</para>
                    /// </summary>
                    [NameInMap("DatabaseUuid")]
                    [Validation(Required=false)]
                    public string DatabaseUuid { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the current principal has write permissions on the protected column. A value of true or false indicates that the permission was evaluated for the current execution. An empty value indicates that the permission was not evaluated, such as SELECT statements that do not check write permissions.</para>
                    /// </summary>
                    [NameInMap("HasWritePermission")]
                    [Validation(Required=false)]
                    public bool? HasWritePermission { get; set; }

                    /// <summary>
                    /// <para>The name of the table to which the sensitive column belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>users</para>
                    /// </summary>
                    [NameInMap("TableName")]
                    [Validation(Required=false)]
                    public string TableName { get; set; }

                    /// <summary>
                    /// <para>The ID of the default masking algorithm when column read authorization is not granted. The configuration at the time is retained even if the authorization is overridden to plaintext.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sys_full_mask</para>
                    /// </summary>
                    [NameInMap("UnauthorizedMaskAlgoId")]
                    [Validation(Required=false)]
                    public string UnauthorizedMaskAlgoId { get; set; }

                    /// <summary>
                    /// <para>The name of the default masking algorithm when column read authorization is not granted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Full masking</para>
                    /// </summary>
                    [NameInMap("UnauthorizedMaskAlgoName")]
                    [Validation(Required=false)]
                    public string UnauthorizedMaskAlgoName { get; set; }

                }

                /// <summary>
                /// <para>The snapshot of protected rows hit by the current SQL statement. This list includes only protected rows with rule IDs. Regular row-level authorization is not included in this list.</para>
                /// </summary>
                [NameInMap("Rows")]
                [Validation(Required=false)]
                public List<ListAgenticGlobalSqlExecutionHistoriesResponseBodyDataProtectedObjectsRows> Rows { get; set; }
                public class ListAgenticGlobalSqlExecutionHistoriesResponseBodyDataProtectedObjectsRows : TeaModel {
                    /// <summary>
                    /// <para>The catalog UUID to which the protected row belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mc-HZ-OfjcNc2z***</para>
                    /// </summary>
                    [NameInMap("CatalogUuid")]
                    [Validation(Required=false)]
                    public string CatalogUuid { get; set; }

                    /// <summary>
                    /// <para>The name of the database to which the protected row belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>user_db</para>
                    /// </summary>
                    [NameInMap("Database")]
                    [Validation(Required=false)]
                    public string Database { get; set; }

                    /// <summary>
                    /// <para>The database UUID to which the protected row belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>md-HZ-fp9K7r***</para>
                    /// </summary>
                    [NameInMap("DatabaseUuid")]
                    [Validation(Required=false)]
                    public string DatabaseUuid { get; set; }

                    /// <summary>
                    /// <para>Indicates whether the filter condition of the rule was injected for the current execution. A value of false indicates that the row was under control but the visitor was fully granted access.</para>
                    /// </summary>
                    [NameInMap("FilterApplied")]
                    [Validation(Required=false)]
                    public bool? FilterApplied { get; set; }

                    /// <summary>
                    /// <para>The filter predicate injected by the rule at the time. This parameter is empty when access is fully granted, denied, or obligations are not executed. It does not include regular row-level authorization predicates and does not use the final predicate after table-level merging.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>name &lt;&gt; &quot;demo&quot;</para>
                    /// </summary>
                    [NameInMap("InjectedPredicate")]
                    [Validation(Required=false)]
                    public string InjectedPredicate { get; set; }

                    /// <summary>
                    /// <para>The rule match type, such as CONDITION or DIMENSION.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CONDITION</para>
                    /// </summary>
                    [NameInMap("MatchType")]
                    [Validation(Required=false)]
                    public string MatchType { get; set; }

                    /// <summary>
                    /// <para>The row permission evaluation result for the current execution. For CONDITION, the value is FULL or NONE. For DIMENSION, the value is FULL, PARTIAL, or NONE. An empty value indicates that the permission was not evaluated.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>NONE</para>
                    /// </summary>
                    [NameInMap("PermissionStatus")]
                    [Validation(Required=false)]
                    public string PermissionStatus { get; set; }

                    /// <summary>
                    /// <para>The ID of the protected row rule.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rule-1</para>
                    /// </summary>
                    [NameInMap("RowRuleId")]
                    [Validation(Required=false)]
                    public string RowRuleId { get; set; }

                    /// <summary>
                    /// <para>The name of the protected row rule.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>name-scope</para>
                    /// </summary>
                    [NameInMap("RuleName")]
                    [Validation(Required=false)]
                    public string RuleName { get; set; }

                    /// <summary>
                    /// <para>The name of the table to which the protected row belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>users</para>
                    /// </summary>
                    [NameInMap("TableName")]
                    [Validation(Required=false)]
                    public string TableName { get; set; }

                    /// <summary>
                    /// <para>The original rule configuration at the time of authentication. For CONDITION, it is the protection condition. For DIMENSION, it is an array of dimension columns. This is independent of whether the filter was injected. Regular row-level authorization does not have this configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>name &lt;&gt; &quot;demo&quot;</para>
                    /// </summary>
                    [NameInMap("UnAuthorizedPredicate")]
                    [Validation(Required=false)]
                    public string UnAuthorizedPredicate { get; set; }

                }

            }

            /// <summary>
            /// <para>The query ID of the current execution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>trace-10001</para>
            /// </summary>
            [NameInMap("QueryId")]
            [Validation(Required=false)]
            public string QueryId { get; set; }

            /// <summary>
            /// <para>The number of returned rows.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ReturnedRows")]
            [Validation(Required=false)]
            public long? ReturnedRows { get; set; }

            /// <summary>
            /// <para>The execution scenario. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>AGENT_QUERY: The agent directly executes the SQL statement.</description></item>
            /// <item><description>WORKFLOW_QUERY: The SQL statement is asynchronously executed through a workflow.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AGENT_QUERY</para>
            /// </summary>
            [NameInMap("Scenario")]
            [Validation(Required=false)]
            public string Scenario { get; set; }

            /// <summary>
            /// <para>The SQL type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT</para>
            /// </summary>
            [NameInMap("SqlType")]
            [Validation(Required=false)]
            public string SqlType { get; set; }

            /// <summary>
            /// <para>The start time of the execution. Format: yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-01 00:00:00</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The workflow ID. This parameter may be empty in non-workflow scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wf-10001</para>
            /// </summary>
            [NameInMap("WorkflowId")]
            [Validation(Required=false)]
            public string WorkflowId { get; set; }

        }

        /// <summary>
        /// <para>The error code. This parameter is empty when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INVALID_PARAMETER</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid endTime format, expected yyyy-MM-dd HH:mm:ss</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>34E01EDD-6A16-4CF0-9541-C644D1BE01AA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request is successful.</description></item>
        /// <item><description>false: The request fails.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
