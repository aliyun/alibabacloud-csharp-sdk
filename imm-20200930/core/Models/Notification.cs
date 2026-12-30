// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class Notification : TeaModel {
        /// <summary>
        /// <para>Uses an OSS file to receive task notifications. After you provide the file URL, detailed task execution information is written to the file in JSON format. In most cases, you only need to receive message notifications through <a href="https://help.aliyun.com/document_detail/161886.html">EventBridge</a>, <a href="https://help.aliyun.com/document_detail/27412.html">MNS</a>, or <a href="https://help.aliyun.com/document_detail/29530.html">RocketMQ</a>. However, if the task execution information is large, such as in compressed file preview or decompression tasks, you can provide this file URL to obtain the specific task execution results.</para>
        /// <para>The OSS URL format is oss://${Bucket}/${Object}. <c>${Bucket}</c> is the name of the OSS bucket that resides in the same region as the current project. <c>${Object}</c> is the full path of the file, including the file name extension.</para>
        /// <remarks>
        /// <para>Notice: This file is not used as a message notification method. It serves only as a container for receiving detailed task execution information. Task status information is sent through message notifications. This file contains only the detailed task execution information.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>oss://test-bucket/test-object.json</para>
        /// </summary>
        [NameInMap("ExtendedMessageURI")]
        [Validation(Required=false)]
        public string ExtendedMessageURI { get; set; }

        /// <summary>
        /// <para>The MNS notification parameter object.</para>
        /// </summary>
        [NameInMap("MNS")]
        [Validation(Required=false)]
        public MNS MNS { get; set; }

        /// <summary>
        /// <para>The RocketMQ notification parameter object.</para>
        /// </summary>
        [NameInMap("RocketMQ")]
        [Validation(Required=false)]
        public RocketMQ RocketMQ { get; set; }

    }

}
