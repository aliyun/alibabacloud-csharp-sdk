// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitFpFileDeleteJobRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the files to be deleted. Separate multiple IDs with commas (,). You can delete up to 200 files at a time. You can obtain the IDs from the response parameters of <a href="https://help.aliyun.com/document_detail/209266.html">Query the file list of a DNA library</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>41e6536e4f2250e2e9bf26cdea19****</para>
        /// </summary>
        [NameInMap("FileIds")]
        [Validation(Required=false)]
        public string FileIds { get; set; }

        /// <summary>
        /// <para>The ID of the DNA library. You can obtain the ID from the response parameters of <a href="https://help.aliyun.com/document_detail/170149.html">Submit a DNA library creation job</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>88c6ca184c0e432bbf5b665e2a15****</para>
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
        /// <para>The ID of the MPS queue, which is used to bind message notifications. You can obtain the ID by navigating to <b>MPS Console</b> &gt; <b>Global Settings</b> &gt; <b>MPS Queues</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ed450ea0bfbd41e29f80a401fb4d****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        /// <summary>
        /// <para>The primary keys of the files to be deleted. Separate multiple primary keys with commas (,). You can delete up to 200 files at a time. You can obtain the primary keys from the response parameters of <a href="https://help.aliyun.com/document_detail/209266.html">Query the file list of a DNA library</a>.</para>
        /// <remarks>
        /// <para>This parameter is currently supported only in the China (Beijing), China (Hangzhou), and China (Shanghai) regions.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>24e0fba7188fae707e146esa54****</para>
        /// </summary>
        [NameInMap("PrimaryKeys")]
        [Validation(Required=false)]
        public string PrimaryKeys { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The custom user data, which supports Chinese and English characters and digits. The maximum length is 128 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example data</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
