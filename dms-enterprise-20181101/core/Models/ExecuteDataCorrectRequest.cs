// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ExecuteDataCorrectRequest : TeaModel {
        /// <summary>
        /// <para>Parameters for executing the data change:</para>
        /// <pre><c>json
        /// &quot;actionDetail&quot; : {
        ///     &quot;grayType&quot;: &quot;FIRST&quot;, // Grayscale type. Valid values: &quot;NONE&quot;, &quot;FIRST&quot;, and &quot;EACH&quot;. NONE means no grayscale. FIRST means pause after the first SQL statement runs successfully. EACH means pause after each SQL statement runs successfully.
        ///     &quot;startTime&quot; :&quot;2021-07-01 00:00:00&quot;, // Start time for scheduled execution. Omit this parameter if you run immediately.
        ///     &quot;endTime&quot; : &quot;2021-07-01 01:00:00&quot;, // End time for scheduled execution. Omit this parameter if you run immediately.
        ///     &quot;transaction&quot; : false,  // Run in transaction mode.
        ///     &quot;backupData&quot; : true, // Back up data.
        ///     &quot;readOnlyCheckEnable&quot;: true // Enable primary/secondary check. Set to true to enable or false to disable.
        ///   }
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;grayType&quot;: &quot;FIRST&quot;,&quot;startTime&quot; : &quot;2021-07-01 00:00:00&quot;, &quot;endTime&quot; : &quot;2021-07-01 01:00:00&quot;, &quot;transaction&quot; : false, &quot;backupData&quot; : true,
        /// &quot;readOnlyCheckEnable&quot;: true }</para>
        /// </summary>
        [NameInMap("ActionDetail")]
        [Validation(Required=false)]
        public Dictionary<string, object> ActionDetail { get; set; }

        /// <summary>
        /// <para>Ticket ID. Call <a href="https://help.aliyun.com/document_detail/144643.html">ListOrders</a> to get this value.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>406****</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public long? OrderId { get; set; }

        /// <summary>
        /// <para>Alibaba Cloud account UID of the user who calls the API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21400447956867****</para>
        /// </summary>
        [NameInMap("RealLoginUserUid")]
        [Validation(Required=false)]
        public string RealLoginUserUid { get; set; }

        /// <summary>
        /// <para>Tenant ID. Call <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> to get this value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public string Tid { get; set; }

    }

}
