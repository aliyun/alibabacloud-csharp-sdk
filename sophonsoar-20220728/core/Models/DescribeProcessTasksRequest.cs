// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class DescribeProcessTasksRequest : TeaModel {
        /// <summary>
        /// <para>The alert ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>48091706570****</para>
        /// </summary>
        [NameInMap("AlertId")]
        [Validation(Required=false)]
        public string AlertId { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>desc</b>: Descending order. This is the default value.</description></item>
        /// <item><description><b>asc</b>: Ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        /// <summary>
        /// <para>The name of the entity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1</para>
        /// </summary>
        [NameInMap("EntityName")]
        [Validation(Required=false)]
        public string EntityName { get; set; }

        /// <summary>
        /// <para>The type of the entity. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ip</b>: IP address entity.</description></item>
        /// <item><description><b>file</b>: File entity.</description></item>
        /// <item><description><b>process</b>: Process entity.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ip</para>
        /// </summary>
        [NameInMap("EntityType")]
        [Validation(Required=false)]
        public string EntityType { get; set; }

        /// <summary>
        /// <para>The UUID of the entity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>69d189e2-ec17-4676-a2fe-02969234****</para>
        /// </summary>
        [NameInMap("EntityUuid")]
        [Validation(Required=false)]
        public string EntityUuid { get; set; }

        /// <summary>
        /// <para>The UUID of the event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c1020ce1-d6a5-11e8-8298-00163e10****</para>
        /// </summary>
        [NameInMap("EventUuid")]
        [Validation(Required=false)]
        public string EventUuid { get; set; }

        /// <summary>
        /// <para>The UUID of the flow task execution record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>550e8400-e29b-41d4-a716-4466***0000</para>
        /// </summary>
        [NameInMap("ExecuteUuid")]
        [Validation(Required=false)]
        public string ExecuteUuid { get; set; }

        /// <summary>
        /// <para>The field by which to sort the results.</para>
        /// <remarks>
        /// <para>You can obtain the value of this parameter from the response of the operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>gmtCreate</para>
        /// </summary>
        [NameInMap("OrderField")]
        [Validation(Required=false)]
        public string OrderField { get; set; }

        /// <summary>
        /// <para>The page number of the page to return. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>Specifies the maximum number of entries to return per page in a paged query. The default number of entries for paging is 20. If the PageSize parameter is left empty, 10 entries are returned by default.</para>
        /// <remarks>
        /// <para>Do not leave this parameter empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The keyword for fuzzy match. The system queries entities, response scenarios, and response parameter fields based on the keyword.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12.x.x.x</para>
        /// </summary>
        [NameInMap("ParamContent")]
        [Validation(Required=false)]
        public string ParamContent { get; set; }

        /// <summary>
        /// <para>The end time of the query for the response time. The value is a 13-digit timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1700031183572</para>
        /// </summary>
        [NameInMap("ProcessActionEnd")]
        [Validation(Required=false)]
        public long? ProcessActionEnd { get; set; }

        /// <summary>
        /// <para>The start time of the query for the response time. The value is a 13-digit timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1700031183572</para>
        /// </summary>
        [NameInMap("ProcessActionStart")]
        [Validation(Required=false)]
        public long? ProcessActionStart { get; set; }

        /// <summary>
        /// <para>The end time of the query for the unblocking time. The value is a 13-digit timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1700031183572</para>
        /// </summary>
        [NameInMap("ProcessRemoveEnd")]
        [Validation(Required=false)]
        public long? ProcessRemoveEnd { get; set; }

        /// <summary>
        /// <para>The start time of the query for the unblocking time. The value is a 13-digit timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1700031183572</para>
        /// </summary>
        [NameInMap("ProcessRemoveStart")]
        [Validation(Required=false)]
        public long? ProcessRemoveStart { get; set; }

        /// <summary>
        /// <para>The UUID of the response strategy.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2584440.html">ListDisposeStrategy</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>92af3c79-1754-4646-9366-9ddbd1e45536_****</para>
        /// </summary>
        [NameInMap("ProcessStrategyUuid")]
        [Validation(Required=false)]
        public string ProcessStrategyUuid { get; set; }

        /// <summary>
        /// <para>The ID of the playbook trigger.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b73d0b08-f1bd-4e8f-967a-8e2982c9****</para>
        /// </summary>
        [NameInMap("ReqUuid")]
        [Validation(Required=false)]
        public string ReqUuid { get; set; }

        /// <summary>
        /// <para>The response rule ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-test-rule</para>
        /// </summary>
        [NameInMap("ResponseRuleId")]
        [Validation(Required=false)]
        public string ResponseRuleId { get; set; }

        /// <summary>
        /// <para>The scenario code of the response task.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://www.alibabacloud.com/help/en/security-center/developer-reference/api-sophonsoar-2022-07-28-describeenumitems">DescribeEnumItems</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>event_xxx_whole_process</para>
        /// </summary>
        [NameInMap("SceneCode")]
        [Validation(Required=false)]
        public string SceneCode { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>125xxxxx9870</para>
        /// </summary>
        [NameInMap("Scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

        /// <summary>
        /// <para>The trigger source of the response task. The value is a string array. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>system</b>: Triggered by manual response to an event.</description></item>
        /// <item><description><b>custom</b>: Triggered by an event based on an automatic response rule.</description></item>
        /// <item><description><b>custom_alert</b>: Triggered by an alert based on an automatic response rule.</description></item>
        /// <item><description><b>soar-manual</b>: Triggered by manually calling a playbook in SOAR.</description></item>
        /// <item><description><b>soar-mdr</b>: Triggered by Managed Security Service.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;system&quot;]</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The unique identifier of the response task.</para>
        /// <remarks>
        /// <para>You can use this parameter to query a specific task. You can obtain the value of this parameter from the response of the operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>150xxxxxxxxx95066</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The list of task statuses. The value is a string array. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>11</b>: Processing.</description></item>
        /// <item><description><b>21</b>: Blocking.</description></item>
        /// <item><description><b>22</b>: Isolating.</description></item>
        /// <item><description><b>23</b>: Completed.</description></item>
        /// <item><description><b>24</b>: Whitelisted.</description></item>
        /// <item><description><b>20</b>: Successful.</description></item>
        /// <item><description><b>90</b>: Failed.</description></item>
        /// <item><description><b>91</b>: Unblocking failed.</description></item>
        /// <item><description><b>92</b>: Isolation removal failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;11&quot;,&quot;21&quot;]</para>
        /// </summary>
        [NameInMap("TaskStatus")]
        [Validation(Required=false)]
        public string TaskStatus { get; set; }

        /// <summary>
        /// <para>The trigger source of the response task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>system</b>: Triggered by manual response to an event.</description></item>
        /// <item><description><b>custom</b>: Triggered by an event based on an automatic response rule.</description></item>
        /// <item><description><b>custom_alert</b>: Triggered by an alert based on an automatic response rule.</description></item>
        /// <item><description><b>soar-manual</b>: Triggered by manually calling a playbook in SOAR.</description></item>
        /// <item><description><b>soar-mdr</b>: Triggered by Managed Security Service.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>system</para>
        /// </summary>
        [NameInMap("TriggerSource")]
        [Validation(Required=false)]
        public string TriggerSource { get; set; }

        /// <summary>
        /// <para>The cloud services associated with the response task. The value is a string array. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>WAF</b>: Web Application Firewall (WAF).</description></item>
        /// <item><description><b>CFW</b>: Cloud Firewall.</description></item>
        /// <item><description><b>Aegis</b>: Security Center.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;WAF&quot;]</para>
        /// </summary>
        [NameInMap("YunCode")]
        [Validation(Required=false)]
        public string YunCode { get; set; }

    }

}
