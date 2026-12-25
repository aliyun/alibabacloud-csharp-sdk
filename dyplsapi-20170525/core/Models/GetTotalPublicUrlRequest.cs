// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dyplsapi20170525.Models
{
    public class GetTotalPublicUrlRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the call record, which is used to identify a call record.</para>
        /// <para>You can obtain the ID by using one of the following methods:</para>
        /// <list type="bullet">
        /// <item><description>Go to the <a href="https://dyplsnext.console.aliyun.com/call">Call Record Query</a> page in the console to query and obtain the <b>call record ID</b>.</description></item>
        /// <item><description>View the <b>call_id</b> field in the <b>recording status report</b> receipt message.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2568900****</para>
        /// </summary>
        [NameInMap("CallId")]
        [Validation(Required=false)]
        public string CallId { get; set; }

        /// <summary>
        /// <para>The time when the call was initiated in the call record.</para>
        /// <para>You can obtain the time by using one of the following methods:</para>
        /// <list type="bullet">
        /// <item><description>Go to the <a href="https://dyplsnext.console.aliyun.com/call">Call Record Query</a> page in the console to query and obtain the <b>call initiation</b> time in the <b>Call Time</b> column.</description></item>
        /// <item><description>View the <b>call_time</b> field in the <b>recording status report</b> receipt message.</description></item>
        /// </list>
        /// <remarks>
        /// <para><b>CallTime</b> does not support parameters in the timestamp format.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-03-05 12:00:00</para>
        /// </summary>
        [NameInMap("CallTime")]
        [Validation(Required=false)]
        public string CallTime { get; set; }

        /// <summary>
        /// <para>Specifies whether to verify the binding relationship. Valid values:</para>
        /// <para><b>true</b>: The binding relationship is verified.</para>
        /// <para><b>false</b>: The binding relationship is not verified.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CheckSubs")]
        [Validation(Required=false)]
        public bool? CheckSubs { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The key of the number pool.</para>
        /// <para>You can obtain the <b>number pool key</b> on the <a href="https://dyplsnext.console.aliyun.com/number-pool">Number Pool Management</a> page in the Phone Number Privacy Protection console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FC12256****</para>
        /// </summary>
        [NameInMap("PartnerKey")]
        [Validation(Required=false)]
        public string PartnerKey { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
