// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class SyncAlertRulesByGroupRequest : TeaModel {
        /// <summary>
        /// <para>The business source (monitoring type), which serves as the identifier for the business source of the rule. This value is consistent with the app code in CloudMonitor 2.0. If you do not specify this parameter, the system attempts to obtain the value from labels._cms_app_name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>managed_service_for_prometheus</para>
        /// </summary>
        [NameInMap("bizSource")]
        [Validation(Required=false)]
        public string BizSource { get; set; }

        /// <summary>
        /// <para>The shared datasource config for the rules. Rules in the list often share the same data source. In this case, you can specify the datasource config in the top-level datasource field instead of specifying it in individual rules. This parameter is of the object type. For more information about each field, see the descriptions of the datasource.* fields.</para>
        /// </summary>
        [NameInMap("datasource")]
        [Validation(Required=false)]
        public AlertRuleDataSource Datasource { get; set; }

        /// <summary>
        /// <para>The group to which the rules belong. A group is the minimum unit for batch rule synchronization. Within the same group under the same user ID, the display name of an alert rule must be unique. The API uses the combination of the user ID, group, and rule display name to determine whether each rule provided in the rules parameter should be created, updated, or deleted.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-cpu</para>
        /// </summary>
        [NameInMap("group")]
        [Validation(Required=false)]
        public string Group { get; set; }

        /// <summary>
        /// <para>The list of alert rule objects for the batch synchronization operation. These alert rules must belong to the same group. The API compares all existing rules in the group with the rules provided in the list to ensure that the rule configurations in the group under the user ID are synchronized with the provided rules after the API call:</para>
        /// <list type="bullet">
        /// <item><description>Create: If a rule exists in the provided list but not in the database, the rule is created.</description></item>
        /// <item><description>Update: If a rule exists in both the provided list and the database, the rule is updated.</description></item>
        /// <item><description>Delete: If a rule does not exist in the provided list but exists in the database, the rule is deleted.
        /// The preceding operations use the combination of the user ID, group, and rule display name as the unique identifier of the rule.
        /// The rules parameter is a list of objects. For more information about the detailed attributes of the rule objects, see the descriptions of the rule.* fields.
        /// A single group can contain up to 50 rules.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("rules")]
        [Validation(Required=false)]
        public List<SyncAlertRulesByGroupRequestRules> Rules { get; set; }
        public class SyncAlertRulesByGroupRequestRules : TeaModel {
            /// <summary>
            /// <para>The annotations of the rule. The key is the annotation key, and the value is the annotation value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;description&quot;:&quot;CPU usage remains high&quot;}</para>
            /// </summary>
            [NameInMap("annotations")]
            [Validation(Required=false)]
            public Dictionary<string, string> Annotations { get; set; }

            /// <summary>
            /// <para>The alert trigger condition for the rule.</para>
            /// </summary>
            [NameInMap("condition")]
            [Validation(Required=false)]
            public AlertRuleCondition Condition { get; set; }

            /// <summary>
            /// <para>The datasource config for the rule. If no specific data source is configured for the rule, the shared data source provided in the request body is used.</para>
            /// </summary>
            [NameInMap("datasource")]
            [Validation(Required=false)]
            public AlertRuleDataSource Datasource { get; set; }

            /// <summary>
            /// <para>The display name of the alert rule. This name is used to match existing rules in the same group during synchronization.</para>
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
            /// <para>The labels of the rule. The key is the label key, and the value is the label value. You can use labels to filter the rule list when you query rules.</para>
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
            /// <para>The alert message that is sent when the alert rule is triggered.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CPU usage remains high</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The query configuration for the rule. This configuration is used to obtain the data required to determine whether to trigger the alert.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("query")]
            [Validation(Required=false)]
            public AlertRuleQuery Query { get; set; }

            /// <summary>
            /// <para>The alert notification configuration for the rule.</para>
            /// </summary>
            [NameInMap("send")]
            [Validation(Required=false)]
            public AlertRuleSend Send { get; set; }

        }

        /// <summary>
        /// <para>The ID of the workspace to which the rules belong. If you do not specify this parameter, the default workspace is used. The default workspace is named in the format of default-cms-userId-regionId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1234567890123456-ap-southeast-1</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
