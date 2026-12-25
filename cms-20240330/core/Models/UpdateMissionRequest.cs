// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateMissionRequest : TeaModel {
        [NameInMap("blueprint")]
        [Validation(Required=false)]
        public UpdateMissionRequestBlueprint Blueprint { get; set; }
        public class UpdateMissionRequestBlueprint : TeaModel {
            [NameInMap("calendar")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintCalendar> Calendar { get; set; }
            public class UpdateMissionRequestBlueprintCalendar : TeaModel {
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                [NameInMap("rrule")]
                [Validation(Required=false)]
                public string Rrule { get; set; }

                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            [NameInMap("cron")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintCron> Cron { get; set; }
            public class UpdateMissionRequestBlueprintCron : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>queue</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>0 * * * *</para>
                /// </summary>
                [NameInMap("cronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("delay")]
                [Validation(Required=false)]
                public int? Delay { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>每小时汇总核心服务的错误日志。</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>每小时服务巡检</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>cron-hourly-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>汇总最近一小时的服务错误日志，输出异常摘要。</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                [NameInMap("runImmediately")]
                [Validation(Required=false)]
                public bool? RunImmediately { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>+0800</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

            }

            [NameInMap("event")]
            [Validation(Required=false)]
            public List<UpdateMissionRequestBlueprintEvent> Event { get; set; }
            public class UpdateMissionRequestBlueprintEvent : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>skip</para>
                /// </summary>
                [NameInMap("concurrencyPolicy")]
                [Validation(Required=false)]
                public string ConcurrencyPolicy { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("debounceSeconds")]
                [Validation(Required=false)]
                public int? DebounceSeconds { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>核心服务出现错误事件时生成分析摘要。</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>服务错误事件分析</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>event-error-check</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>test-logstore</para>
                /// </summary>
                [NameInMap("logstore")]
                [Validation(Required=false)]
                public string Logstore { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("maxConcurrency")]
                [Validation(Required=false)]
                public int? MaxConcurrency { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>test-project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>分析匹配到的错误事件，汇总影响范围和建议处理步骤。</para>
                /// </summary>
                [NameInMap("prompt")]
                [Validation(Required=false)]
                public string Prompt { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <list type="bullet">
                /// <item><description>| where stage = &quot;ResponseStarted&quot;</description></item>
                /// </list>
                /// </summary>
                [NameInMap("spl")]
                [Validation(Required=false)]
                public string Spl { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>600</para>
                /// </summary>
                [NameInMap("timeoutSeconds")]
                [Validation(Required=false)]
                public int? TimeoutSeconds { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public Dictionary<string, object> Variables { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>test-workspace</para>
                /// </summary>
                [NameInMap("workspace")]
                [Validation(Required=false)]
                public string Workspace { get; set; }

            }

        }

        [NameInMap("configuration")]
        [Validation(Required=false)]
        public UpdateMissionRequestConfiguration Configuration { get; set; }
        public class UpdateMissionRequestConfiguration : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>99</para>
            /// </summary>
            [NameInMap("credits")]
            [Validation(Required=false)]
            public int? Credits { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>{&quot;reportLanguage&quot;:&quot;zh-CN&quot;}</para>
            /// </summary>
            [NameInMap("customConfig")]
            [Validation(Required=false)]
            public Dictionary<string, object> CustomConfig { get; set; }

            [NameInMap("enableShareToken")]
            [Validation(Required=false)]
            public bool? EnableShareToken { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>{&quot;temperature&quot;:0.3}</para>
            /// </summary>
            [NameInMap("modelConfig")]
            [Validation(Required=false)]
            public string ModelConfig { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <h1>每小时服务巡检</h1>
            /// <ol>
            /// <item><description>每小时检查当前工作空间内核心服务的错误率、请求量和响应耗时。将结果与上一小时对比，并记录明显变化的服务名称和发生时间。</description></item>
            /// <item><description>查看异常时段的错误日志，按服务汇总错误类型和数量。对照同一时段的告警，说明哪些告警与日志中的异常对应，并标出需要进一步核对的现象。</description></item>
            /// <item><description>输出本次巡检报告，写明观测时间范围、主要发现和待跟进事项。将报告发送给任务绑定的通知对象。若核心指标保持稳定，报告中记录巡检范围和检查时间。</description></item>
            /// <item><description>在报告中注明数据来源和观测时间窗口，附上便于复查的日志检索条件。按影响范围排序，优先列出需要当班人员确认的异常。</description></item>
            /// </ol>
            /// </summary>
            [NameInMap("plan")]
            [Validation(Required=false)]
            public string Plan { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>每小时检查核心服务的错误率和响应延迟，并汇总异常。</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-employee</para>
        /// </summary>
        [NameInMap("digitalEmployeeName")]
        [Validation(Required=false)]
        public string DigitalEmployeeName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>每小时服务巡检</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        [NameInMap("notification")]
        [Validation(Required=false)]
        public UpdateMissionRequestNotification Notification { get; set; }
        public class UpdateMissionRequestNotification : TeaModel {
            [NameInMap("call")]
            [Validation(Required=false)]
            public List<string> Call { get; set; }

            /// <summary>
            /// <para>按小写 provider 分组的 IM 接收目标；键为 provider（如 dingtalk、slack、wecom、msteams），不是 Connector 名称。配置目标本身不触发任务结束自动群发。</para>
            /// </summary>
            [NameInMap("connector")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> Connector { get; set; }

            [NameInMap("contactGroup")]
            [Validation(Required=false)]
            public List<string> ContactGroup { get; set; }

            [NameInMap("dingtalk")]
            [Validation(Required=false)]
            public List<string> Dingtalk { get; set; }

            [NameInMap("email")]
            [Validation(Required=false)]
            public List<string> Email { get; set; }

            [NameInMap("feishu")]
            [Validation(Required=false)]
            public List<string> Feishu { get; set; }

            [NameInMap("slack")]
            [Validation(Required=false)]
            public List<string> Slack { get; set; }

            [NameInMap("sms")]
            [Validation(Required=false)]
            public List<string> Sms { get; set; }

            [NameInMap("webhook")]
            [Validation(Required=false)]
            public List<string> Webhook { get; set; }

            [NameInMap("wechat")]
            [Validation(Required=false)]
            public List<string> Wechat { get; set; }

        }

        [NameInMap("notificationPolicy")]
        [Validation(Required=false)]
        public UpdateMissionRequestNotificationPolicy NotificationPolicy { get; set; }
        public class UpdateMissionRequestNotificationPolicy : TeaModel {
            /// <summary>
            /// <para>按小写 provider 分组的 HIL 卡片接收目标；键为 provider（如 dingtalk、slack、wecom、msteams），不是 Connector 名称。未配置时不转发 HIL 卡片。</para>
            /// </summary>
            [NameInMap("hilChannels")]
            [Validation(Required=false)]
            public Dictionary<string, List<MissionConnectorTarget>> HilChannels { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>test_workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>{&quot;workspace&quot;:&quot;ws&quot;}</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public Dictionary<string, object> Variables { get; set; }

    }

}
