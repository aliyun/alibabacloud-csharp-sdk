// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class QuerySmarttagJobRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the smart tag job to query. You can obtain the ID from the response parameters of the <a href="https://help.aliyun.com/document_detail/478786.html">SubmitSmarttagJob</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>88c6ca184c0e47098a5b665e2****</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The additional request parameters, represented as a JSON string. Example: {&quot;labelResultType&quot;:&quot;auto&quot;}. The labelResultType parameter is of the String type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>auto: machine tagging results.</para>
        /// </description></item>
        /// <item><description><para>hmi: human-machine collaboration results.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;labelResultType&quot;:&quot;auto&quot;}</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

    }

}
