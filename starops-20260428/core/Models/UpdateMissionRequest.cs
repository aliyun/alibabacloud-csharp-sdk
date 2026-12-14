// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class UpdateMissionRequest : TeaModel {
        /// <summary>
        /// <para>The scheduling blueprint configuration of the mission. Currently, cron (scheduled) and event (event-triggered) types are supported. The calendar type is not supported. A single mission can have up to 10 blueprints. When updating, the type of an existing blueprint cannot be changed. For the event type, the workspace, project, and logstore fields cannot be modified.</para>
        /// </summary>
        [NameInMap("blueprint")]
        [Validation(Required=false)]
        public UpdateMissionRequestBlueprint Blueprint { get; set; }
        public class UpdateMissionRequestBlueprint : TeaModel {
            /// <summary>
            /// <para>Reserved field. Not currently supported. The list of calendar-based scheduled blueprints. Do not use this field.</para>
            /// </summary>
            [NameInMap("calendar")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintCalendar> Calendar { get; set; }
            public class UpdateMissionRequestBlueprintCalendar : TeaModel {
                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The concurrent execution policy. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>skip: Skips the current trigger if the previous task is not completed.</description></item>
                /// <item><description>queue: Queues the task for execution.
                /// Default value: skip.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The trigger delay time in seconds. Valid values: 0 to 86400. Default value: 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The description of the blueprint. The description can be up to 512 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Periodically checks the health status of core services daily and outputs an inspection report</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The display name of the blueprint. The name can be up to 255 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily health inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The unique identifier of the blueprint. The identifier must be unique within the current mission and can be 1 to 64 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>calendar-daily-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The task scheduling priority. Valid values: 1 to 10. A larger value indicates a higher priority. Default value: 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The execution instruction (prompt) passed to the digital employee when the task is triggered. The prompt can be up to 65,536 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the error logs and latency metrics of core services over the past 24 hours and output an inspection summary</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The iCalendar RRULE recurrence rule expression that complies with RFC 5545. The expression can be up to 1,024 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FREQ=WEEKLY;BYDAY=MO,WE,FR;BYHOUR=9;BYMINUTE=0</para>
                /// </summary>
                [NameInMap("rrule")]
                [Validation(Required=false)]
                public string Rrule { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) Specifies whether to trigger an execution immediately after creation or enablement. Do not use this field.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The scheduling time zone. The format is ±HHMM. Default value: +0800.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The timeout period for a single task execution in seconds. Valid values: 60 to 7200. Default value: 3600.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>(Reserved field. Not currently supported.) The custom variable key-value pairs passed to the blueprint task. The variables are specified as a JSON object where values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;env&quot;:&quot;prod&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of cron timed scheduling blueprints.</para>
            /// </summary>
            [NameInMap("cron")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintCron> Cron { get; set; }
            public class UpdateMissionRequestBlueprintCron : TeaModel {
                /// <summary>
                /// <para>The concurrent execution policy. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>skip: Skips the current trigger if the previous task is not completed.</description></item>
                /// <item><description>queue: Queues the task for execution.
                /// Default value: skip.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The standard cron expression. The minimum trigger interval is 5 minutes. The expression can be up to 256 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 9 * * *</para>
                /// </summary>
                [NameInMap("cronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>The trigger delay time in seconds. Valid values: 0 to 86400. Default value: 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>The description of the blueprint. The description can be up to 512 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Periodically checks the health status of core services daily and outputs an inspection report</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the blueprint. The name can be up to 255 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily health inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The unique identifier of the blueprint. The identifier must be unique within the current mission and can be 1 to 64 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cron-daily-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The task scheduling priority. Valid values: 1 to 10. A larger value indicates a higher priority. Default value: 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The execution instruction (prompt) passed to the digital employee when the task is triggered. The prompt can be up to 65,536 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the error logs and latency metrics of core services over the past 24 hours and output an inspection summary</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>Reserved field. Not currently supported. Specifies whether to trigger an execution immediately after creation or enablement. Do not use this field.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>The scheduling time zone. The format is ±HHMM. Default value: +0800.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>The timeout period for a single task execution in seconds. Valid values: 60 to 7200. Default value: 3600.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The custom variable key-value pairs passed to the blueprint task. The variables are specified as a JSON object where values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;env&quot;:&quot;prod&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of event-triggered blueprints based on log or workspace events.</para>
            /// </summary>
            [NameInMap("event")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintEvent> Event { get; set; }
            public class UpdateMissionRequestBlueprintEvent : TeaModel {
                /// <summary>
                /// <para>The concurrent control policy for event triggers. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>skip: If set to skip, the current trigger is skipped when the number of tasks that execute concurrently reaches maxConcurrency.</description></item>
                /// <item><description>queue: If set to queue, tasks are not currently queued and are processed as direct triggers.
                /// Default value: skip.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The event aggregation debounce time window in seconds. Valid values: 60 to 3600. Default value: 300.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("debounceSeconds")]
                [Validation(Required=false)]
                public int? DebounceSeconds { get; set; }

                /// <summary>
                /// <para>The description of the blueprint. The description can be up to 512 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Periodically checks the health status of core services daily and outputs an inspection report</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the blueprint. The name can be up to 255 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily health inspection</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The unique identifier of the blueprint. The identifier must be unique within the current mission and can be 1 to 64 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>event-daily-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service (SLS) Logstore to which the event source belongs. This field must be specified together with project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>service-error-logstore</para>
                /// </summary>
                [NameInMap("logstore")]
                [Validation(Required=false)]
                public string Logstore { get; set; }

                /// <summary>
                /// <para>The maximum number of concurrent event-triggered tasks. Valid values: 1 to 100. Default value: 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("maxConcurrency")]
                [Validation(Required=false)]
                public int? MaxConcurrency { get; set; }

                /// <summary>
                /// <para>The task scheduling priority. Valid values: 1 to 10. A larger value indicates a higher priority. Default value: 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service (SLS) project to which the event source belongs. This field must be specified together with logstore.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ops-log-project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The execution instruction (prompt) passed to the digital employee when the task is triggered. The prompt can be up to 65,536 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check the error logs and latency metrics of core services over the past 24 hours and output an inspection summary</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>The Search Processing Language (SPL) statement for event filtering. The statement must start with an asterisk (*) and use pipe filtering (for example, * | where level = &quot;ERROR&quot;). If left empty, all events are forwarded.</para>
                /// 
                /// <b>Example:</b>
                /// <list type="bullet">
                /// <item><description>| where level = &quot;ERROR&quot;</description></item>
                /// </list>
                /// </summary>
                [NameInMap("spl")]
                [Validation(Required=false)]
                public string Spl { get; set; }

                /// <summary>
                /// <para>The task timeout period in seconds. Valid values: 60 to 7200. Default value: 3600. Automatic event triggers currently do not cancel tasks based on this timeout value. This value is only used to check the time window for incomplete tasks when manually triggered through RunMissionTask.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The custom variable key-value pairs passed to the blueprint task. The variables are specified as a JSON object where values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;env&quot;:&quot;prod&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

                /// <summary>
                /// <para>The name of the observability workspace to which the monitored events belong. Specify either this field or project/logstore, or use them in combination.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default-workspace</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

        }

        /// <summary>
        /// <para>The runtime configuration of the mission. Subfields that are not provided retain their original values.</para>
        /// </summary>
        [NameInMap("configuration")]
        [Validation(Required=false)]
        public UpdateMissionRequestConfiguration Configuration { get; set; }
        public class UpdateMissionRequestConfiguration : TeaModel {
            /// <summary>
            /// <para>Reserved field. Not currently supported. The maximum credit quota for the mission. Currently, this value is only saved and displayed, and does not trigger quota interception. Do not rely on this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("credits")]
            [Validation(Required=false)]
            public int? Credits { get; set; }

            /// <summary>
            /// <para>The user-defined extended configuration key-value pairs. The configuration is specified as a JSON object where values must be strings. The platform only persistently saves and displays the configuration without parsing the specific content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;reportLanguage&quot;:&quot;zh-CN&quot;}</para>
            /// </summary>
            [NameInMap("customConfig")]
            [Validation(Required=false)]
            public Dictionary<string, object> CustomConfig { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable a login-free sharing link for task report artifacts.</para>
            /// </summary>
            [NameInMap("enableShareToken")]
            [Validation(Required=false)]
            public bool? EnableShareToken { get; set; }

            /// <summary>
            /// <para>The JSON string for model configuration. Supports specifying provider and modelId (which must be provided in pairs), as well as inference parameters such as temperature, maxTokens, contextWindow, enableThinking, thinkingBudget, preserveThinking, and reasoningEffort.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;provider&quot;:&quot;qwen&quot;,&quot;modelId&quot;:&quot;qwen3-max&quot;,&quot;temperature&quot;:0.3}</para>
            /// </summary>
            [NameInMap("modelConfig")]
            [Validation(Required=false)]
            public string ModelConfig { get; set; }

            /// <summary>
            /// <para>The execution plan description of the mission in Markdown text. This field is optional. If configured, it is used to guide task execution. If not empty, the length must be 256 to 40,960 bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <h1>Daily inspection plan</h1>
            /// <ol>
            /// <item><description>Check the error rate and latency changes of core services in the target workspace over the past 24 hours.</description></item>
            /// <item><description>Summarize anomaly alerting and locate the root cause, generate an inspection report, and send it to the notification channel.</description></item>
            /// </ol>
            /// </summary>
            [NameInMap("plan")]
            [Validation(Required=false)]
            public string Plan { get; set; }

        }

        /// <summary>
        /// <para>The description of the mission. The description can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Automatically checks the health status of core services daily and summarizes alerts</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the associated digital employee. You must pass the original digital employee name when calling this operation. This field cannot be modified through the update operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ops-bot</para>
        /// </summary>
        [NameInMap("digitalEmployeeName")]
        [Validation(Required=false)]
        public string DigitalEmployeeName { get; set; }

        /// <summary>
        /// <para>The display name of the mission. The name can be up to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Daily inspection task</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>Specifies the overall enablement status of the mission. Setting this parameter to true or false synchronously starts or stops the subordinate blueprints. If this parameter is not specified, the original status is retained.</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The mission notification configuration, including a list of CloudMonitor notification recipient IDs (the total number of recipients, excluding connectors, must not exceed 10) and IM connector receiving targets.</para>
        /// </summary>
        [NameInMap("notification")]
        [Validation(Required=false)]
        public UpdateMissionRequestNotification Notification { get; set; }
        public class UpdateMissionRequestNotification : TeaModel {
            /// <summary>
            /// <para>Reserved field. This field is not currently supported. The voice notification channel is currently disabled. Do not use this field.</para>
            /// </summary>
            [NameInMap("call")]
            [Validation(Required=false)]
            public List<string> Call { get; set; }

            /// <summary>
            /// <para>The notification recipient mapping grouped by IM platform identifier (lowercase; supported values: dingtalk, feishu, lark, wecom, slack, and msteams).</para>
            /// </summary>
            [NameInMap("connector")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> Connector { get; set; }

            /// <summary>
            /// <para>Reserved field. This field is not currently supported. The contact group notification channel is not currently active. Do not use this field.</para>
            /// </summary>
            [NameInMap("contactGroup")]
            [Validation(Required=false)]
            public List<string> ContactGroup { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor DingTalk chatbot IDs.</para>
            /// </summary>
            [NameInMap("dingtalk")]
            [Validation(Required=false)]
            public List<string> Dingtalk { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor contact IDs (the contacts must have email addresses configured).</para>
            /// </summary>
            [NameInMap("email")]
            [Validation(Required=false)]
            public List<string> Email { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor Lark bot IDs.</para>
            /// </summary>
            [NameInMap("feishu")]
            [Validation(Required=false)]
            public List<string> Feishu { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor Slack bot IDs.</para>
            /// </summary>
            [NameInMap("slack")]
            [Validation(Required=false)]
            public List<string> Slack { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor contact IDs (the contacts must have phone numbers configured).</para>
            /// </summary>
            [NameInMap("sms")]
            [Validation(Required=false)]
            public List<string> Sms { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor custom alert webhook IDs.</para>
            /// </summary>
            [NameInMap("webhook")]
            [Validation(Required=false)]
            public List<string> Webhook { get; set; }

            /// <summary>
            /// <para>The list of CloudMonitor WeCom bot IDs.</para>
            /// </summary>
            [NameInMap("wechat")]
            [Validation(Required=false)]
            public List<string> Wechat { get; set; }

        }

        /// <summary>
        /// <para>The mission notification policy configuration, which includes the event routing region, workspace, and human-in-the-loop (HIL) notification channels.</para>
        /// </summary>
        [NameInMap("notificationPolicy")]
        [Validation(Required=false)]
        public UpdateMissionRequestNotificationPolicy NotificationPolicy { get; set; }
        public class UpdateMissionRequestNotificationPolicy : TeaModel {
            /// <summary>
            /// <para>The human-in-the-loop (HIL) interactive card recipient mapping grouped by IM platform identifier (lowercase; supported values: dingtalk, feishu, lark, wecom, slack, and msteams).</para>
            /// </summary>
            [NameInMap("hilChannels")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> HilChannels { get; set; }

            /// <summary>
            /// <para>The ID of the region associated with the notification policy. This parameter must be specified together with the workspace parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The name of the observability workspace associated with the notification policy. This parameter must be specified together with the region parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default-workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The mission-level custom variable key-value pairs (JSON object, where values are strings). These variables cannot be modified after creation. If this field is passed during an update, it is ignored and the original values are retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public Dictionary<string, object> Variables { get; set; }

    }

}
