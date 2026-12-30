// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateMissionRequest : TeaModel {
        /// <summary>
        /// <para>The execution blueprint for long-running tasks. You can configure cron-based scheduled triggers and event triggers. When this parameter is specified, the blueprints are updated based on the submitted list, and existing blueprints retain their original trigger types.</para>
        /// </summary>
        [NameInMap("blueprint")]
        [Validation(Required=false)]
        public UpdateMissionRequestBlueprint Blueprint { get; set; }
        public class UpdateMissionRequestBlueprint : TeaModel {
            /// <summary>
            /// <para>The reserved list of calendar scheduling blueprints. Passing a non-empty list returns <c>400 NotSupported</c>. Omit this field when updating through this operation.</para>
            /// </summary>
            [NameInMap("calendar")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintCalendar> Calendar { get; set; }
            public class UpdateMissionRequestBlueprintCalendar : TeaModel {
                /// <summary>
                /// <para>Reserved. The concurrent execution policy of the calendar-triggered blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>Reserved. The trigger delay for the calendar schedule, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>Reserved. The description of the calendar-triggered blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarize the error rate of core services every day</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>Reserved. The display name of the calendar-triggered blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Calendar inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>Reserved. The unique identifier of the calendar-triggered blueprint in the mission.</para>
                /// 
                /// <b>Example:</b>
                /// <para>calendar-daily-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>Reserved. The scheduling priority of the calendar-triggered blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>Reserved. The execution instruction passed to the digital employee when the calendar trigger fires.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the error logs of core services and summarize exceptions</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>Reserved. The iCalendar recurrence rule expression for the calendar trigger.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FREQ=DAILY</para>
                /// </summary>
                [NameInMap("rrule")]
                [Validation(Required=false)]
                public string Rrule { get; set; }

                /// <summary>
                /// <para>Reserved. The switch for immediate triggering of the calendar schedule.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>Reserved. The time zone offset for the calendar schedule, in the <c>±HHMM</c> format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>Reserved. The execution timeout setting for a single calendar schedule, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>Reserved. The custom variables passed to the calendar blueprint. Use a JSON object to represent the variables, where the values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;reportFormat&quot;:&quot;summary&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of blueprints executed on a schedule based on cron expressions. Each blueprint configures the execution content and scheduling parameters for the scheduled trigger.</para>
            /// </summary>
            [NameInMap("cron")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintCron> Cron { get; set; }
            public class UpdateMissionRequestBlueprintCron : TeaModel {
                /// <summary>
                /// <para>The concurrent execution policy when cron triggers overlap. <c>skip</c> indicates skipping the current trigger, and <c>queue</c> indicates queuing.</para>
                /// 
                /// <b>Example:</b>
                /// <para>queue</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The cron expression used to specify the trigger time of the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 * * * *</para>
                /// </summary>
                [NameInMap("cronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>The trigger delay for the cron schedule, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>The description of the cron-based blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarize the error logs of core services every hour</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the cron-based blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hourly service inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The identifier of the cron-based blueprint. The blueprint identifier must be unique within the same mission.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cron-hourly-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The scheduling priority of the cron-triggered task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The execution instruction passed to the digital employee when the cron trigger fires.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarize the service error logs from the last hour and output an exception summary</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>The reserved switch for immediate triggering. Omit this field in the current call.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>The time zone offset used for the cron expression, in the <c>±HHMM</c> format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>The execution timeout duration for a single cron task, in seconds. Valid values: 60 to 7200.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The custom variables passed to the cron task. Use a JSON object to represent the variables, where the values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of blueprints triggered by logs or workspace events. Each blueprint can specify the event source, filter conditions, and execution content.</para>
            /// </summary>
            [NameInMap("event")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintEvent> Event { get; set; }
            public class UpdateMissionRequestBlueprintEvent : TeaModel {
                /// <summary>
                /// <para>The concurrency policy for event triggers. <c>skip</c> skips the current trigger when the concurrency limit is reached. <c>queue</c> directly attempts to trigger in the current implementation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The aggregation debounce window for events, in seconds. Events within the window are aggregated before triggering a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("debounceSeconds")]
                [Validation(Required=false)]
                public int? DebounceSeconds { get; set; }

                /// <summary>
                /// <para>The description of the event-triggered blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Generate an analysis summary when an error event occurs in core services</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the event-triggered blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Service error event analysis</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The identifier of the event-triggered blueprint. The blueprint identifier must be unique within the same mission.</para>
                /// 
                /// <b>Example:</b>
                /// <para>event-error-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The name of the SLS Logstore for the custom event source, provided in pairs with <c>project</c>. The original Logstore is retained when updating an existing event blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-logstore</para>
                /// </summary>
                [NameInMap("logstore")]
                [Validation(Required=false)]
                public string Logstore { get; set; }

                /// <summary>
                /// <para>The maximum number of concurrent tasks allowed for the event blueprint under the <c>skip</c> policy. New triggers are skipped when this concurrency limit is reached.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("maxConcurrency")]
                [Validation(Required=false)]
                public int? MaxConcurrency { get; set; }

                /// <summary>
                /// <para>The scheduling priority of the event-triggered task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service (SLS) project for the custom event source, provided in pairs with <c>logstore</c>. The original project is retained when updating an existing event blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The execution instruction passed to the digital employee when the event trigger fires.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Analyze the matched error events, and summarize the impact scope and recommended handling steps</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>The Search Processing Language (SPL) filter statement for the event source, executed before triggering the digital employee. Use <c>*</c> as the input, followed by pipeline filter conditions. If left empty, all events are forwarded.</para>
                /// 
                /// <b>Example:</b>
                /// <list type="bullet">
                /// <item><description>| where stage = &quot;ResponseStarted&quot;</description></item>
                /// </list>
                /// </summary>
                [NameInMap("spl")]
                [Validation(Required=false)]
                public string Spl { get; set; }

                /// <summary>
                /// <para>The timeout setting for the event blueprint, in seconds. Valid values: 60 to 7200. It is used to check unfinished tasks during manual triggering.</para>
                /// 
                /// <b>Example:</b>
                /// <para>600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The custom variables passed to the event task. Use a JSON object to represent the variables, where the values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

                /// <summary>
                /// <para>The name of the CloudMonitor workspace where the default event source is located. This can be omitted when using a custom <c>project</c> and <c>logstore</c>. The original workspace is retained when updating an existing default event source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-workspace</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

        }

        /// <summary>
        /// <para>The runtime configuration of the mission, including the execution plan, model configuration, and custom configuration. Omitted configuration sub-fields retain their original values.</para>
        /// </summary>
        [NameInMap("configuration")]
        [Validation(Required=false)]
        public UpdateMissionRequestConfiguration Configuration { get; set; }
        public class UpdateMissionRequestConfiguration : TeaModel {
            /// <summary>
            /// <para>The reserved credit limit for the mission. Currently, this configuration is only saved and echoed back.</para>
            /// 
            /// <b>Example:</b>
            /// <para>99</para>
            /// </summary>
            [NameInMap("credits")]
            [Validation(Required=false)]
            public int? Credits { get; set; }

            /// <summary>
            /// <para>The custom configuration of the mission. Use a JSON object to represent the configuration, where the values are strings. The service saves and returns the submitted configuration content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;reportLanguage&quot;:&quot;zh-CN&quot;}</para>
            /// </summary>
            [NameInMap("customConfig")]
            [Validation(Required=false)]
            public Dictionary<string, object> CustomConfig { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the login-free sharing link for task report artifacts. Set to <c>true</c> to enable, or <c>false</c> to disable.</para>
            /// </summary>
            [NameInMap("enableShareToken")]
            [Validation(Required=false)]
            public bool? EnableShareToken { get; set; }

            /// <summary>
            /// <para>The model configuration, passed as a serialized JSON object string. When setting the model, both <c>provider</c> and <c>modelId</c> must be provided. You can also set only supported inference parameters such as <c>temperature</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;temperature&quot;:0.3}</para>
            /// </summary>
            [NameInMap("modelConfig")]
            [Validation(Required=false)]
            public string ModelConfig { get; set; }

            /// <summary>
            /// <para>The Markdown plan that guides the execution of the mission. When not empty, the length must be 256 to 40,960 bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <h1>Hourly service inspection</h1>
            /// <ol>
            /// <item><description>Check the error rate, request volume, and response latency of core services in the current workspace every hour. Compare the results with the previous hour, and record the service names with significant changes and the time of occurrence.</description></item>
            /// <item><description>View the error logs during the abnormal period, and summarize the error types and counts by service. Compare with the alerts during the same period, explain which alerts correspond to the exceptions in the logs, and highlight phenomena that require further verification.</description></item>
            /// <item><description>Output the inspection report for this session, specifying the observation time range, main findings, and follow-up items. Send the report to the notification recipients bound to the node. If the core metrics remain stable, record the inspection scope and check time in the report.</description></item>
            /// <item><description>Specify the data source and observation time window in the report, and attach log search conditions for easy review. Sort by impact scope, prioritizing exceptions that require confirmation by on-duty personnel</description></item>
            /// </ol>
            /// </summary>
            [NameInMap("plan")]
            [Validation(Required=false)]
            public string Plan { get; set; }

        }

        /// <summary>
        /// <para>The description of the mission, which can summarize the mission objectives and inspection content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Check the error rate and response latency of core services every hour, and summarize exceptions</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the digital employee currently bound to the mission. Enter the original bound name to retain the binding during the update.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-employee</para>
        /// </summary>
        [NameInMap("digitalEmployeeName")]
        [Validation(Required=false)]
        public string DigitalEmployeeName { get; set; }

        /// <summary>
        /// <para>The display name of the mission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hourly service inspection</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The enabled status of the long-term task. Set to <c>true</c> to enable or <c>false</c> to disable. The settings are synchronized to the subordinate blueprints. If omitted, the existing enabled status is retained.</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The notification settings for long-term nodes. You can specify CloudMonitor Notification Recipient IDs and the accept targets of instant messaging connectors.</para>
        /// </summary>
        [NameInMap("notification")]
        [Validation(Required=false)]
        public UpdateMissionRequestNotification Notification { get; set; }
        public class UpdateMissionRequestNotification : TeaModel {
            /// <summary>
            /// <para>The reserved list of Notification Recipient IDs for voice call notifications. Omit this channel when you invoke the operation.</para>
            /// </summary>
            [NameInMap("call")]
            [Validation(Required=false)]
            public List<string> Call { get; set; }

            /// <summary>
            /// <para>The IM connector notification targets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;slack&quot;:[{&quot;id&quot;:&quot;C0DEMO12345&quot;,&quot;targetType&quot;:&quot;group&quot;,&quot;displayName&quot;:&quot;Inspection Notification Group&quot;}]}</para>
            /// </summary>
            [NameInMap("connector")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> Connector { get; set; }

            /// <summary>
            /// <para>The reserved list of Notification Recipient IDs for alert contact group notifications. Omit this channel when you invoke the operation.</para>
            /// </summary>
            [NameInMap("contactGroup")]
            [Validation(Required=false)]
            public List<string> ContactGroup { get; set; }

            /// <summary>
            /// <para>The list of object IDs for CloudMonitor DingTalk chatbots.</para>
            /// </summary>
            [NameInMap("dingtalk")]
            [Validation(Required=false)]
            public List<string> Dingtalk { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor contact IDs for email notifications. You must configure a valid email address for the contacts.</para>
            /// </summary>
            [NameInMap("email")]
            [Validation(Required=false)]
            public List<string> Email { get; set; }

            /// <summary>
            /// <para>The list of object IDs for CloudMonitor Lark chatbots.</para>
            /// </summary>
            [NameInMap("feishu")]
            [Validation(Required=false)]
            public List<string> Feishu { get; set; }

            /// <summary>
            /// <para>The list of object IDs for CloudMonitor Slack chatbots.</para>
            /// </summary>
            [NameInMap("slack")]
            [Validation(Required=false)]
            public List<string> Slack { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor contact IDs for text message notifications. You must configure a valid mobile phone number for the contacts.</para>
            /// </summary>
            [NameInMap("sms")]
            [Validation(Required=false)]
            public List<string> Sms { get; set; }

            /// <summary>
            /// <para>The list of object IDs for CloudMonitor custom alert webhooks.</para>
            /// </summary>
            [NameInMap("webhook")]
            [Validation(Required=false)]
            public List<string> Webhook { get; set; }

            /// <summary>
            /// <para>The list of object IDs for CloudMonitor WeCom chatbots.</para>
            /// </summary>
            [NameInMap("wechat")]
            [Validation(Required=false)]
            public List<string> Wechat { get; set; }

        }

        /// <summary>
        /// <para>The notification policy for long-term nodes, including the routing region, workspace, and instant messaging notification channels for human-in-the-loop (HIL) interventions.</para>
        /// </summary>
        [NameInMap("notificationPolicy")]
        [Validation(Required=false)]
        public UpdateMissionRequestNotificationPolicy NotificationPolicy { get; set; }
        public class UpdateMissionRequestNotificationPolicy : TeaModel {
            /// <summary>
            /// <para>The HIL IM notification channels.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;slack&quot;:[{&quot;id&quot;:&quot;C0DEMO12345&quot;,&quot;targetType&quot;:&quot;group&quot;,&quot;displayName&quot;:&quot;Inspection Notification Group&quot;}]}</para>
            /// </summary>
            [NameInMap("hilChannels")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> HilChannels { get; set; }

            /// <summary>
            /// <para>The region ID associated with the notification policy. Provide this parameter in pairs with <c>workspace</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The name of the CloudMonitor workspace associated with the notification policy. Provide this parameter in pairs with <c>region</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The custom variables at the long-term task level. Represented as a JSON object, where variable values are strings. The original variables of the task are retained during updates.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;workspace&quot;:&quot;ws&quot;}</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public Dictionary<string, object> Variables { get; set; }

    }

}
