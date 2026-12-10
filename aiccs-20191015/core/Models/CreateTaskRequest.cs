// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiccs20191015.Models
{
    public class CreateTaskRequest : TeaModel {
        /// <summary>
        /// <para>The call string, which includes the callee information and parameter list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>LIST</b>: <c>05715678****,05715679****</c></description></item>
        /// <item><description><b>JSON</b>: <c>{&quot;ParamNames&quot;:[&quot;name&quot;,&quot;age&quot;],&quot;CalleeList&quot;:[{&quot;Callee&quot;:&quot;1810000****&quot;,&quot;Params&quot;:[&quot;Zhang San&quot;,&quot;20&quot;]},{&quot;Callee&quot;:&quot;1810001****&quot;,&quot;Params&quot;:[&quot;Li Si&quot;,&quot;21&quot;]}]}</c>. ParamNames represents the list of parameter names, and Params represents the list of parameter values.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The order of the parameter name list and the parameter value list must match.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>A maximum of 1,000 callee numbers are supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ParamNames&quot;:[&quot;name&quot;,&quot;age&quot;],&quot;CalleeList&quot;:[{&quot;Callee&quot;:&quot;1810000****&quot;,&quot;Params&quot;:[&quot;Zhang San&quot;,&quot;20&quot;]},{&quot;Callee&quot;:&quot;1810001****&quot;,&quot;Params&quot;:[&quot;Li Si&quot;,&quot;21&quot;]}]}</para>
        /// </summary>
        [NameInMap("CallString")]
        [Validation(Required=false)]
        public string CallString { get; set; }

        /// <summary>
        /// <para>The type of the call string. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>LIST</b></description></item>
        /// <item><description><b>JSON</b></description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>JSON</para>
        /// </summary>
        [NameInMap("CallStringType")]
        [Validation(Required=false)]
        public string CallStringType { get; set; }

        /// <summary>
        /// <para>The caller ID for outbound calls.</para>
        /// <remarks>
        /// <para>The number must be purchased. Separate multiple numbers with commas (,).</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0571<b><b>5678,0571</b></b>5679</para>
        /// </summary>
        [NameInMap("Caller")]
        [Validation(Required=false)]
        public string Caller { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The number of redial attempts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("RetryCount")]
        [Validation(Required=false)]
        public int? RetryCount { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically redial. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Redial.</description></item>
        /// <item><description><b>0</b>: Do not redial.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RetryFlag")]
        [Validation(Required=false)]
        public int? RetryFlag { get; set; }

        /// <summary>
        /// <para>The redial interval. Unit: minutes. The value must be greater than 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("RetryInterval")]
        [Validation(Required=false)]
        public int? RetryInterval { get; set; }

        /// <summary>
        /// <para>The call statuses that require redialing. Separate multiple statuses with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>200010</b>: Power off.</description></item>
        /// <item><description><b>200011</b>: Service suspended.</description></item>
        /// <item><description><b>200002</b>: Busy.</description></item>
        /// <item><description><b>200012</b>: Call failure.</description></item>
        /// <item><description><b>200005</b>: Unreachable.</description></item>
        /// <item><description><b>200003</b>: No answer.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>200010,200011</para>
        /// </summary>
        [NameInMap("RetryStatusCode")]
        [Validation(Required=false)]
        public string RetryStatusCode { get; set; }

        /// <summary>
        /// <para>The ID of the chatbot (script ID). This parameter specifies the chatbot script used to initiate the call.</para>
        /// <para>You can obtain the script ID on the <a href="https://aiccs.console.aliyun.com/patter/list">Script Management</a> page in the console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12****</para>
        /// </summary>
        [NameInMap("RobotId")]
        [Validation(Required=false)]
        public string RobotId { get; set; }

        /// <summary>
        /// <para>The number of concurrent calls (number of agents).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("SeatCount")]
        [Validation(Required=false)]
        public string SeatCount { get; set; }

        /// <summary>
        /// <para>Specifies whether to start the task immediately. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("StartNow")]
        [Validation(Required=false)]
        public bool? StartNow { get; set; }

        /// <summary>
        /// <para>The task name. The name supports Chinese and English characters and must be 0 to 30 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test task</para>
        /// </summary>
        [NameInMap("TaskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The working days. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Monday.</description></item>
        /// <item><description><b>2</b>: Tuesday.</description></item>
        /// <item><description><b>3</b>: Wednesday.</description></item>
        /// <item><description><b>4</b>: Thursday.</description></item>
        /// <item><description><b>5</b>: Friday.</description></item>
        /// <item><description><b>6</b>: Saturday.</description></item>
        /// <item><description><b>7</b>: Sunday.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("WorkDay")]
        [Validation(Required=false)]
        public string WorkDay { get; set; }

        /// <summary>
        /// <para>The list of working hours, accurate to the minute.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10:00-12:00,13:00-14:00</para>
        /// </summary>
        [NameInMap("WorkTimeList")]
        [Validation(Required=false)]
        public string WorkTimeList { get; set; }

    }

}
