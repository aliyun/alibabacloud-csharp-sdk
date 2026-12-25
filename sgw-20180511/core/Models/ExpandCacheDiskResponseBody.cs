// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class ExpandCacheDiskResponseBody : TeaModel {
        /// <summary>
        /// <para>The URL that is used to pay for the subscription cache disk.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://common-buy.aliyun.com/?commodityCode=hcs_sgw_csg_pre&request=%7B%22gateway_id%22:%22gw-0007va9bnidei3s8a***%E2%80%9D,%E2%80%9DdirectBuy%22:%22false%22,%22gateway_class%22:%22standard%22,%22cache_cloud_efficiency_size%22:0%7D&regionId=cn-hangzhou#/buy">https://common-buy.aliyun.com/?commodityCode=hcs_sgw_csg_pre&amp;request={&quot;gateway_id&quot;:&quot;gw-0007va9bnidei3s8a***”,”directBuy&quot;:&quot;false&quot;,&quot;gateway_class&quot;:&quot;standard&quot;,&quot;cache_cloud_efficiency_size&quot;:0}&amp;regionId=cn-hangzhou#/buy</a></para>
        /// </summary>
        [NameInMap("BuyURL")]
        [Validation(Required=false)]
        public string BuyURL { get; set; }

        /// <summary>
        /// <para>The status code. A status code of 200 indicates that the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The message that is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F8B59F29-453D-49BF-8673-EEB8F9F2D5C6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Yes.</description></item>
        /// <item><description>false: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The ID of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>t-000eg44nmxbsh3qk3***</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
