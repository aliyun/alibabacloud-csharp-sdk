// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eventbridge20200401.Models
{
    public class ListRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Success</b>: The operation is successful.</description></item>
        /// <item><description><b>Other values</b>: Error codes. For more information, see Error codes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListRulesResponseBodyData Data { get; set; }
        public class ListRulesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The pagination token. If more results are available, this token is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>The list of rules.</para>
            /// </summary>
            [NameInMap("Rules")]
            [Validation(Required=false)]
            public List<ListRulesResponseBodyDataRules> Rules { get; set; }
            public class ListRulesResponseBodyDataRules : TeaModel {
                /// <summary>
                /// <para>The creation timestamp.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1607071602000</para>
                /// </summary>
                [NameInMap("CreatedTimestamp")]
                [Validation(Required=false)]
                public long? CreatedTimestamp { get; set; }

                /// <summary>
                /// <para>The description of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The detailed information.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{
                ///   &quot;Error&quot;: &quot;create vpc resource failed: &quot;
                /// }</para>
                /// </summary>
                [NameInMap("DetailMap")]
                [Validation(Required=false)]
                public Dictionary<string, object> DetailMap { get; set; }

                /// <summary>
                /// <para>The name of the event bus.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo</para>
                /// </summary>
                [NameInMap("EventBusName")]
                [Validation(Required=false)]
                public string EventBusName { get; set; }

                /// <summary>
                /// <para>The event pattern in JSON format. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>stringEqual mode</b>: A maximum of five expressions are allowed for each field in the map structure.</description></item>
                /// <item><description><b>stringExpression mode</b>: A maximum of five expressions are allowed for each field in the map structure.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;source&quot;:[&quot;acs.oss&quot;],&quot;type&quot;:[&quot;oss:BucketQueried:GetBucketStat&quot;]}</para>
                /// </summary>
                [NameInMap("FilterPattern")]
                [Validation(Required=false)]
                public string FilterPattern { get; set; }

                /// <summary>
                /// <para>The ARN of the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs:eventbridge:cn-hangzhou:123456789098****:eventbus/default/rule/myRule3</para>
                /// </summary>
                [NameInMap("RuleARN")]
                [Validation(Required=false)]
                public string RuleARN { get; set; }

                /// <summary>
                /// <para>The name of the event rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tf-testacc-rule</para>
                /// </summary>
                [NameInMap("RuleName")]
                [Validation(Required=false)]
                public string RuleName { get; set; }

                /// <summary>
                /// <para>The status of the rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>ENABLE</b>: The rule is enabled. This is the default status.</para>
                /// </description></item>
                /// <item><description><para><b>DISABLE</b>: The rule is disabled.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ENABLE</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The list of event targets.</para>
                /// </summary>
                [NameInMap("Targets")]
                [Validation(Required=false)]
                public List<ListRulesResponseBodyDataRulesTargets> Targets { get; set; }
                public class ListRulesResponseBodyDataRulesTargets : TeaModel {
                    /// <summary>
                    /// <para>The delivery endpoint URL.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>acs:mns:cn-hangzhou:123456789098****:queues/myqueue</para>
                    /// </summary>
                    [NameInMap("Endpoint")]
                    [Validation(Required=false)]
                    public string Endpoint { get; set; }

                    /// <summary>
                    /// <para>The fault tolerance policy. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>ALL</b>: Fault tolerance is allowed. When an exception occurs, the execution is not blocked. If the retry policy is exceeded, the message is delivered to the dead-letter queue or discarded based on the configuration.</description></item>
                    /// <item><description><b>NONE</b>: Fault tolerance is not allowed. When an exception occurs and the retry policy is exceeded, the execution is blocked.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ALL</para>
                    /// </summary>
                    [NameInMap("ErrorsTolerance")]
                    [Validation(Required=false)]
                    public string ErrorsTolerance { get; set; }

                    /// <summary>
                    /// <para>The custom ID of the event target.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Mlm123456JHd2Rs****</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The push selector.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PARAM_TRANSFORMER</para>
                    /// </summary>
                    [NameInMap("PushSelector")]
                    [Validation(Required=false)]
                    public string PushSelector { get; set; }

                    /// <summary>
                    /// <para>The type of the event target. For more information, see <a href="https://help.aliyun.com/document_detail/185887.html">Event target parameters</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>acs.mns.queue</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Specified parameter Limit is not valid.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier generated by Alibaba Cloud for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C7043799-F4DA-5290-9249-97C35987****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the operation is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
