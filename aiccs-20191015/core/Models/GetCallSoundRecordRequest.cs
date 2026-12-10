// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiccs20191015.Models
{
    public class GetCallSoundRecordRequest : TeaModel {
        /// <summary>
        /// <para>The unique ID of the call.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2717996.html">RobotCall</a> operation and view the <b>Data</b> response parameter to obtain this value.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>125165515022^11195613****</para>
        /// </summary>
        [NameInMap("CallId")]
        [Validation(Required=false)]
        public string CallId { get; set; }

        /// <summary>
        /// <para>The call creation time. Format: YYYY-MM-DD hh:mm:ss.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2717996.html">RobotCall</a> operation and view the <b>date</b> parameter in the <b>Response Header</b> to obtain this value.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-10-15 08:56:23</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
