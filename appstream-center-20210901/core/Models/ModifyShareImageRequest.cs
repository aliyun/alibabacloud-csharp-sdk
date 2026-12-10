// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ModifyShareImageRequest : TeaModel {
        /// <summary>
        /// <para>The list of destination Alibaba Cloud account IDs to which you want to share the image. When you call this operation, you must specify at least one of AddAccount and RemoveAccount, and at least one of the lists must not be empty. If both lists are empty (not specifying a parameter is also considered empty), the operation returns the InvalidParameter.AddAccount/RemoveAccount error.</para>
        /// </summary>
        [NameInMap("AddAccount")]
        [Validation(Required=false)]
        public List<long?> AddAccount { get; set; }

        /// <summary>
        /// <para>The business line. Only the Enterprise Edition scenario is supported. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public int? BizType { get; set; }

        /// <summary>
        /// <para>The ID of the source image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>img-bp13mu****</para>
        /// </summary>
        [NameInMap("ImageId")]
        [Validation(Required=false)]
        public string ImageId { get; set; }

        /// <summary>
        /// <para>The product type, such as cloud desktop, cloud application, or workstation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CloudDesktop</para>
        /// </summary>
        [NameInMap("ProductType")]
        [Validation(Required=false)]
        public string ProductType { get; set; }

        /// <summary>
        /// <para>The list of destination Alibaba Cloud account IDs from which you want to cancel image sharing. When you call this operation, you must specify at least one of AddAccount and RemoveAccount, and at least one of the lists must not be empty. If both lists are empty (not specifying a parameter is also considered empty), the operation returns the InvalidParameter.AddAccount/RemoveAccount error.</para>
        /// </summary>
        [NameInMap("RemoveAccount")]
        [Validation(Required=false)]
        public List<long?> RemoveAccount { get; set; }

    }

}
