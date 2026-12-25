// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dyplsapi20170525.Models
{
    public class QueryRecordFileDownloadUrlRequest : TeaModel {
        /// <summary>
        /// <para>The call record ID, which is used to identify a call record.</para>
        /// <para>You can obtain the call record ID by using one of the following methods:</para>
        /// <list type="bullet">
        /// <item><description>Query call records on the <a href="https://dyplsnext.console.aliyun.com/call">Call Record Query</a> page in the console to obtain the <b>call record ID</b>.</description></item>
        /// <item><description>View the <b>call_id</b> field in the <b>Recording Status Report</b> receipt message.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>416*********bd50</para>
        /// </summary>
        [NameInMap("CallId")]
        [Validation(Required=false)]
        public string CallId { get; set; }

        /// <summary>
        /// <para>The call start time in the call record.</para>
        /// <para>You can obtain the call start time by using one of the following methods:</para>
        /// <list type="bullet">
        /// <item><description>Query call records on the <a href="https://dyplsnext.console.aliyun.com/call">Call Record Query</a> page in the console to obtain the <b>call start</b> time in the <b>Call Time</b> column.</description></item>
        /// <item><description>View the <b>call_time</b> field in the <b>Recording Status Report</b> receipt message.</description></item>
        /// </list>
        /// <remarks>
        /// <para><b>CallTime</b> does not support parameters in the timestamp format.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2019-03-05 12:00:00</para>
        /// </summary>
        [NameInMap("CallTime")]
        [Validation(Required=false)]
        public string CallTime { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The number pool key.</para>
        /// <para>You can obtain the <b>number pool key</b> on the <a href="https://dyplsnext.console.aliyun.com/number-pool">Number Pool Management</a> page in the Phone Number Privacy Protection console.</para>
        /// <remarks>
        /// <para>Required when <b>ProductType</b> is empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>FC10000012345****</para>
        /// </summary>
        [NameInMap("PoolKey")]
        [Validation(Required=false)]
        public string PoolKey { get; set; }

        /// <summary>
        /// <para>The product type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>AXB_170</b></description></item>
        /// <item><description><b>AXN_170</b></description></item>
        /// <item><description><b>AXN_95</b></description></item>
        /// <item><description><b>AXN_EXTENSION_REUSE</b></description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter applies to former Alidayu customers and can be ignored by Alibaba Cloud users.</description></item>
        /// <item><description>Required when <b>PoolKey</b> is empty.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>AXB_170</para>
        /// </summary>
        [NameInMap("ProductType")]
        [Validation(Required=false)]
        public string ProductType { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
