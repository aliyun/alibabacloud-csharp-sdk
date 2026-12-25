// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetMissionResponseBody : TeaModel {
        /// <summary>
        /// <para>The scheduling blueprint configuration of the long-term task, grouped by Cron, calendar, and event triggers.</para>
        /// </summary>
        [NameInMap("blueprint")]
        [Validation(Required=false)]
        public GetMissionResponseBodyBlueprint Blueprint { get; set; }
        public class GetMissionResponseBodyBlueprint : TeaModel {
            /// <summary>
            /// <para>The list of saved calendar scheduling blueprints, which use RRULE to describe recurrence rules.</para>
            /// </summary>
            [NameInMap("calendar")]
            [Validation(Required=false)]
            public List<GetMissionResponseBodyBlueprintCalendar> Calendar { get; set; }
            public class GetMissionResponseBodyBlueprintCalendar : TeaModel {
                /// <summary>
                /// <para>The concurrency policy configuration saved for the calendar blueprint. Valid values: <c>skip</c> and <c>queue</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The delay in seconds after the scheduled trigger time for the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>The description of the calendar blueprint, which describes the execution content of the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Periodically checks the application health status based on calendar rules</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the calendar blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Calendar health check</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>Indicates whether the calendar blueprint is enabled.</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The unique identifier of the blueprint in the current long-term task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ca</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The scheduling priority configuration when the blueprint triggers a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The execution instruction passed to the digital employee when the blueprint triggers a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Checks the application health status and records anomalies</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>The iCalendar RRULE recurrence rule for calendar scheduling.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FREQ=DAILY</para>
                /// </summary>
                [NameInMap("rrule")]
                [Validation(Required=false)]
                public string Rrule { get; set; }

                /// <summary>
                /// <para>Indicates whether the task is configured to run immediately when the schedule is created or enabled.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>The scheduling time zone of the blueprint, represented as a <c>±HHMM</c> offset from UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>The timeout configuration in seconds for a single task triggered by the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The variable object passed to the task triggered by the blueprint, where both keys and values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of blueprints that are triggered on a schedule by using Cron expressions.</para>
            /// </summary>
            [NameInMap("cron")]
            [Validation(Required=false)]
            public List<GetMissionResponseBodyBlueprintCron> Cron { get; set; }
            public class GetMissionResponseBodyBlueprintCron : TeaModel {
                /// <summary>
                /// <para>The concurrent execution policy of the blueprint. A value of <c>skip</c> indicates that the current trigger is skipped if a task is already running. A value of <c>queue</c> indicates that the task is queued.</para>
                /// 
                /// <b>Example:</b>
                /// <para>queue</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The Cron expression used to determine the trigger time of the scheduled task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 * * * *</para>
                /// </summary>
                [NameInMap("cronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>The delay in seconds after the scheduled trigger time for the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <para>The description of the Cron blueprint, which describes the execution content of the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Checks application error logs and response latencies every hour</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the Cron blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hourly health check</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>Indicates whether the Cron blueprint is enabled.</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The unique identifier of the blueprint in the current long-term task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>id1</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The scheduling priority configuration when the blueprint triggers a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The execution instruction passed to the digital employee when the blueprint triggers a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarize application errors and slow requests from the past hour</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>Indicates whether the task is configured to run immediately when the schedule is created or enabled.</para>
                /// </summary>
                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <para>The scheduling time zone of the blueprint, represented as a <c>±HHMM</c> offset from UTC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>+0000</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <para>The timeout configuration in seconds for a single task triggered by the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The variable object passed to the task triggered by the blueprint, where both keys and values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;k&quot;:&quot;v&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            /// <summary>
            /// <para>The list of blueprints triggered by logs or events within the workspace.</para>
            /// </summary>
            [NameInMap("event")]
            [Validation(Required=false)]
            public List<GetMissionResponseBodyBlueprintEvent> Event { get; set; }
            public class GetMissionResponseBodyBlueprintEvent : TeaModel {
                /// <summary>
                /// <para>The concurrency control policy for event triggers. Valid values: <c>skip</c> and <c>queue</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <para>The window length in seconds used to aggregate events after the first event enters the waiting state.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("debounceSeconds")]
                [Validation(Required=false)]
                public int? DebounceSeconds { get; set; }

                /// <summary>
                /// <para>The description of the event blueprint, which describes the execution content of the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Aggregates application error events and generates anomaly analysis</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the event blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Application alert analysis</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>Indicates whether the event blueprint is enabled.</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The unique identifier of the blueprint in the current long-term task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>e1</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service Logstore where the custom event source is located, paired with <c>project</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-logstore</para>
                /// </summary>
                [NameInMap("logstore")]
                [Validation(Required=false)]
                public string Logstore { get; set; }

                /// <summary>
                /// <para>The maximum number of event-triggered tasks allowed to run concurrently for the blueprint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("maxConcurrency")]
                [Validation(Required=false)]
                public int? MaxConcurrency { get; set; }

                /// <summary>
                /// <para>The scheduling priority configuration when the blueprint triggers a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The name of the Simple Log Service project where the custom event source is located, paired with <c>logstore</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The execution instruction passed to the digital employee when the blueprint triggers a task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Analyzes aggregated application error events and provides troubleshooting clues</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <para>The SPL filter statement executed before events enter the trigger log. It starts with <c>*</c> and can include filter conditions added through pipes.</para>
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
                /// <para>The timeout configuration in seconds for the event blueprint. When triggered manually, it is used to check whether unfinished tasks exist within the specified time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <para>The variable object passed to the task triggered by the blueprint, where both keys and values are strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

                /// <summary>
                /// <para>The name of the observability workspace associated with the event blueprint, returned with the blueprint if configured.</para>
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
        /// <para>The runtime configuration of the long-term task, including the execution plan, model configuration, and user-defined configuration.</para>
        /// </summary>
        [NameInMap("configuration")]
        [Validation(Required=false)]
        public GetMissionResponseBodyConfiguration Configuration { get; set; }
        public class GetMissionResponseBodyConfiguration : TeaModel {
            /// <summary>
            /// <para>The reserved credit limit for the long-term task, echoed based on the saved configuration value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>42</para>
            /// </summary>
            [NameInMap("credits")]
            [Validation(Required=false)]
            public int? Credits { get; set; }

            /// <summary>
            /// <para>The user-defined extended configuration object, where all values are strings.</para>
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
            /// <para>The model configuration, returned as a JSON string. When a model is specified, <c>provider</c> and <c>modelId</c> appear in pairs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;temperature&quot;:0.3}</para>
            /// </summary>
            [NameInMap("modelConfig")]
            [Validation(Required=false)]
            public string ModelConfig { get; set; }

            /// <summary>
            /// <para>The execution plan of the long-term task, returned as Markdown text.</para>
            /// 
            /// <b>Example:</b>
            /// <h1>Application health inspection plan</h1>
            /// <ol>
            /// <item><description>Query application error logs, request volumes, and response latencies from the past hour in the task workspace, and record services with anomalies.</description></item>
            /// <item><description>Compare the anomalies with time series metrics from the same time period to organize the occurrence time, impact scope, and troubleshooting clues.</description></item>
            /// <item><description>Summarize the inspection results, generate an inspection report, and send it to the configured notification recipients for this task</description></item>
            /// </ol>
            /// </summary>
            [NameInMap("plan")]
            [Validation(Required=false)]
            public string Plan { get; set; }

        }

        /// <summary>
        /// <para>The creation time of the long-term task, returned in the <c>YYYY-MM-DD HH:mm:ss</c> format.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-06-01 08:00:00</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the long-term task, which describes the task objectives and execution content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Periodically checks application error rates and response latencies, and summarizes anomalies</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the digital employee associated with the long-term task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ops-bot</para>
        /// </summary>
        [NameInMap("digitalEmployeeName")]
        [Validation(Required=false)]
        public string DigitalEmployeeName { get; set; }

        /// <summary>
        /// <para>The display name of the long-term task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Application health inspection</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The overall enabled status of the long-term task.</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The name of the long-term task, which identifies the task within the associated account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>m-plain</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The notification recipient configuration for the long-term task, including CloudMonitor notification recipient IDs and IM connector receiving targets.</para>
        /// </summary>
        [NameInMap("notification")]
        [Validation(Required=false)]
        public GetMissionResponseBodyNotification Notification { get; set; }
        public class GetMissionResponseBodyNotification : TeaModel {
            /// <summary>
            /// <para>Reserved field. The IDs of voice notification recipients.</para>
            /// </summary>
            [NameInMap("call")]
            [Validation(Required=false)]
            public List<string> Call { get; set; }

            /// <summary>
            /// <para>The IM connector notification targets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;slack&quot;:[{&quot;id&quot;:&quot;C01EXAMPLE1&quot;,&quot;displayName&quot;:&quot;On-call notification group&quot;,&quot;targetType&quot;:&quot;group&quot;}]}</para>
            /// </summary>
            [NameInMap("connector")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> Connector { get; set; }

            /// <summary>
            /// <para>Reserved field. The IDs of CloudMonitor contact groups.</para>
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
            /// <para>The IDs of CloudMonitor contacts configured with email addresses.</para>
            /// </summary>
            [NameInMap("email")]
            [Validation(Required=false)]
            public List<string> Email { get; set; }

            /// <summary>
            /// <para>The IDs of CloudMonitor Lark chatbots.</para>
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
            /// <para>The IDs of CloudMonitor contacts configured with phone numbers.</para>
            /// </summary>
            [NameInMap("sms")]
            [Validation(Required=false)]
            public List<string> Sms { get; set; }

            /// <summary>
            /// <para>The IDs of CloudMonitor custom webhook objects.</para>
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
        /// <para>The notification policy configuration for the long-term task, including the associated region, workspace, and human-in-the-loop (HIL) notification channels.</para>
        /// </summary>
        [NameInMap("notificationPolicy")]
        [Validation(Required=false)]
        public GetMissionResponseBodyNotificationPolicy NotificationPolicy { get; set; }
        public class GetMissionResponseBodyNotificationPolicy : TeaModel {
            /// <summary>
            /// <para>The HIL IM notification channels.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;slack&quot;:[{&quot;id&quot;:&quot;C02EXAMPLE2&quot;,&quot;displayName&quot;:&quot;On-call confirmation group&quot;,&quot;targetType&quot;:&quot;group&quot;}]}</para>
            /// </summary>
            [NameInMap("hilChannels")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> HilChannels { get; set; }

            /// <summary>
            /// <para>The ID of the region associated with the notification policy, paired with <c>workspace</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The name of the observability workspace associated with the notification policy, paired with <c>region</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default-workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The request ID for the current query, used to trace call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>41A7F2BC-7C30-49A2-8E11-10AB32CD45EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The last update time of the long-term task, returned in the <c>YYYY-MM-DD HH:mm:ss</c> format.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-06-02 09:30:00</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

        /// <summary>
        /// <para>The variable object at the long-term task level. The value is a string, such as the workspace or region used by the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;workspace&quot;:&quot;default-workspace&quot;,&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public Dictionary<string, object> Variables { get; set; }

    }

}
