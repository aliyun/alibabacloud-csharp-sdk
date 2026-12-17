// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitFpDBDeleteJobRequest : TeaModel {
        /// <summary>
        /// <para>The operation type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Purge</b>: clears the DNA library. This removes all content in the DNA library without deleting the library itself.</para>
        /// </description></item>
        /// <item><description><para><b>Delete</b>: deletes the DNA library. New fingerprint libraries with a modelId in the range of [11, 14] only support this operation.</para>
        /// </description></item>
        /// <item><description><para>Default value: <b>Purge</b>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Purge</para>
        /// </summary>
        [NameInMap("DelType")]
        [Validation(Required=false)]
        public string DelType { get; set; }

        /// <summary>
        /// <para>The ID of the DNA library. You can obtain the ID from the response parameters of the <a href="https://help.aliyun.com/document_detail/170149.html">Submit a DNA library creation job</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>88c6ca184c0e47098a5b665e2a12****</para>
        /// </summary>
        [NameInMap("FpDBId")]
        [Validation(Required=false)]
        public string FpDBId { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the MPS queue, which is used to bind message notifications. You can obtain the ID by choosing <b>MPS console</b> &gt; <b>Global settings</b> &gt; <b>MPS queues</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fb712a6890464059b1b2ea7c8647****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The custom data. It supports Chinese and English characters, digits, and other characters, and can be up to 128 bytes in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example data</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
