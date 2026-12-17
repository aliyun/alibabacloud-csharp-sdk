// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class ListMediaWorkflowExecutionsRequest : TeaModel {
        /// <summary>
        /// <para>The OSS bucket of the input file specified for the media workflow. The URL must follow RFC 3986 (UTF-8 encoded and URL-encoded for reserved characters). For more information, see <a href="https://help.aliyun.com/document_detail/423796.html">URL encoding</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example-****.cn-hangzhou.aliyuncs.com/test****.flv">http://example-****.cn-hangzhou.aliyuncs.com/test****.flv</a></para>
        /// </summary>
        [NameInMap("InputFileURL")]
        [Validation(Required=false)]
        public string InputFileURL { get; set; }

        /// <summary>
        /// <para>The maximum number of media workflow execution instances to return. Valid values: <c>[1,100]</c>. Default value: <b>10</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaximumPageSize")]
        [Validation(Required=false)]
        public long? MaximumPageSize { get; set; }

        /// <summary>
        /// <para>The ID of the media workflow for which you want to query execution instances. You can obtain the ID from the <b>MPS console</b> &gt; <b>Workflow Management</b> &gt; <b>Workflow Settings</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>43b7335a4b1d4fe883670036affb****</para>
        /// </summary>
        [NameInMap("MediaWorkflowId")]
        [Validation(Required=false)]
        public string MediaWorkflowId { get; set; }

        /// <summary>
        /// <para>The name of the media workflow. You can obtain the name from the <b>MPS console</b> &gt; <b>Workflow Management</b> &gt; <b>Workflow Settings</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-mediaworkflow-****</para>
        /// </summary>
        [NameInMap("MediaWorkflowName")]
        [Validation(Required=false)]
        public string MediaWorkflowName { get; set; }

        /// <summary>
        /// <para>The token used to return the next page. The token is a 32-bit UUID. When you request the first page, leave NextPageToken empty. When you request subsequent pages, pass the NextPageToken value returned from the previous page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39f8e0bc005e4f309379701645f4****</para>
        /// </summary>
        [NameInMap("NextPageToken")]
        [Validation(Required=false)]
        public string NextPageToken { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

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
