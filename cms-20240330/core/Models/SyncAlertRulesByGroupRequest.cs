// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class SyncAlertRulesByGroupRequest : TeaModel {
        /// <summary>
        /// <para>The business source (monitoring type) and the identifier of the rule business source. This value is consistent with the app code in CloudMonitor 2.0. If you do not specify this parameter, the system attempts to obtain the value from labels._cms_app_name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>managed_service_for_prometheus</para>
        /// </summary>
        [NameInMap("bizSource")]
        [Validation(Required=false)]
        public string BizSource { get; set; }

        /// <summary>
        /// <para>Rules in the rules list often share the same data source. In this case, you can specify the datasource config in the top-level datasource field instead of specifying it in each rule. This is an object type. For details about each field, see the datasource.* field descriptions.</para>
        /// </summary>
        [NameInMap("datasource")]
        [Validation(Required=false)]
        public AlertRuleDataSource Datasource { get; set; }

        /// <summary>
        /// <para>The group to which the rules belong. A group is the minimum unit for batch rule synchronization. The displayName of an alert rule must be unique within the same group under the same userId. The API uses userId+group+rule.displayName to determine whether each rule provided in the rules parameter should be created, updated, or deleted.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-cpu</para>
        /// </summary>
        [NameInMap("group")]
        [Validation(Required=false)]
        public string Group { get; set; }

        /// <summary>
        /// <para>The list of alert rule objects for the batch synchronization operation. These alert rules must belong to the same group. The API compares all rules under the group with the rules list parameter to ensure that after the call, the rule configurations in the group under the userId are synchronized with the rules parameter:
        /// ● Create: If a rule exists in the rules list but not in the database, it is created.
        /// ● Update: If a rule exists in both the rules list and the database, it is updated.
        /// ● Delete: If a rule does not exist in the rules list but exists in the database, it is deleted.
        /// The preceding actions use the passed userId+group+rule.displayName as the unique identifier of the rule.
        /// rules is a list of objects. For detailed properties of the rule objects, see the rule.* field descriptions.
        /// The number of rules in a group cannot exceed 50.</para>
        /// </summary>
        [NameInMap("rules")]
        [Validation(Required=false)]
        public List<SyncAlertRulesByGroupRequestRules> Rules { get; set; }
        public class SyncAlertRulesByGroupRequestRules : TeaModel {
            /// <summary>
            /// <para>The annotations of the rule. The key is the annotation key and the value is the annotation value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;description&quot;:&quot;The CPU usage remains high&quot;}</para>
            /// </summary>
            [NameInMap("annotations")]
            [Validation(Required=false)]
            public Dictionary<string, string> Annotations { get; set; }

            /// <summary>
            /// <para>The cause of the alert rule.</para>
            /// </summary>
            [NameInMap("condition")]
            [Validation(Required=false)]
            public AlertRuleCondition Condition { get; set; }

            /// <summary>
            /// <para>The datasource config used by this rule. If no separate data source is configured for the rule, the shared data source provided in the request body is used.</para>
            /// </summary>
            [NameInMap("datasource")]
            [Validation(Required=false)]
            public AlertRuleDataSource Datasource { get; set; }

            /// <summary>
            /// <para>The display name of the alert rule, which is used to match existing rules in the same group during synchronization.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cpu-usage-high</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the alert rule. A value of <c>true</c> indicates that the rule is enabled. A value of <c>false</c> indicates that the rule is disabled.</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The alert check interval. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("interval")]
            [Validation(Required=false)]
            public long? Interval { get; set; }

            /// <summary>
            /// <para>The labels of the rule. The key is the label key and the value is the label value. When you query rules, you can use labels to filter the rule list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;env&quot;:&quot;prod&quot;}</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public Dictionary<string, string> Labels { get; set; }

            /// <summary>
            /// <para>The severity level of the alert. Common values include <c>CRITICAL</c>, <c>ERROR</c>, <c>WARNING</c>, and <c>INFO</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WARNING</para>
            /// </summary>
            [NameInMap("level")]
            [Validation(Required=false)]
            public string Level { get; set; }

            /// <summary>
            /// <para>The alert message used when the alert rule is triggered.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The CPU usage remains high</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The query configuration of the rule, which is used to obtain the data required to determine whether to trigger the alert.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("query")]
            [Validation(Required=false)]
            public AlertRuleQuery Query { get; set; }

            /// <summary>
            /// <para>The alert notification configuration of the rule.</para>
            /// </summary>
            [NameInMap("send")]
            [Validation(Required=false)]
            public AlertRuleSend Send { get; set; }

        }

        /// <summary>
        /// <para>The ID of the workspace to which the rules belong. If you do not specify this parameter, the default workspace is used. The naming convention for the default workspace is default-cms-userId-regionId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1234567890123456-ap-southeast-1</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
