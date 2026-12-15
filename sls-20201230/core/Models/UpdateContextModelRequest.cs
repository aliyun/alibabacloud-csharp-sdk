// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateContextModelRequest : TeaModel {
        /// <summary>
        /// <para>The model description. If this field is not passed, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>End-to-end coverage from order creation to payment</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name. The maximum length is 256 characters, and Chinese characters are supported. <b>If this field is not passed, the original value is retained</b>. If an empty string is explicitly passed, the field is cleared.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order analysis model</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The referenced sources. The keys are project names, so the same project does not appear repeatedly. The values are arrays of selected Logstore names under the project. The structure is exactly the same as that used during creation: <c>[&quot;*&quot;]</c> indicates all Logstores under the project. Otherwise, it is a list of exact Logstore names. Empty arrays <c>[]</c>, mixing <c>[&quot;*&quot;]</c> with specific names, and names containing <c>*</c> are all rejected with a 400 error. <b>If this field is not passed, the original value is retained</b> because this operation is a partial update and only modifies the passed fields. <b>Unlike creation, passing an empty object <c>{}</c> is rejected with a 400 error</b>. To unbind all sources, delete the model and recreate it. Effective time: After a project or Logstore is <b>added</b>, the content is usually updated within a few seconds. After a project or Logstore is <b>removed</b>, the previously synchronized elements are retained for a period of time and cleaned up by automatic periodic synchronization. During this period, they can still be queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;cn-hangzhou-app-logs&quot;: [&quot;*&quot;], &quot;cn-hangzhou-order-logs&quot;: [&quot;accesslog&quot;, &quot;errorlog&quot;]}</para>
        /// </summary>
        [NameInMap("sources")]
        [Validation(Required=false)]
        public Dictionary<string, List<string>> Sources { get; set; }

    }

}
