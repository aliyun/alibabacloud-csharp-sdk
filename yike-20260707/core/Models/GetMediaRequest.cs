// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class GetMediaRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the validity period, in seconds, of the file URL that requires authentication for access.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("AuthTimeout")]
        [Validation(Required=false)]
        public long? AuthTimeout { get; set; }

        /// <summary>
        /// <para>The business configuration, which is a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;UrlType&quot;:&quot;raw&quot;}</para>
        /// </summary>
        [NameInMap("BizConfig")]
        [Validation(Required=false)]
        public string BizConfig { get; set; }

        /// <summary>
        /// <para>This parameter is currently unavailable.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4">https://example-bucket.oss-cn-shanghai.aliyuncs.com/example.mp4</a></para>
        /// </summary>
        [NameInMap("InputURL")]
        [Validation(Required=false)]
        public string InputURL { get; set; }

        /// <summary>
        /// <para>Specifies whether to query public media assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsPublicAsset")]
        [Validation(Required=false)]
        public bool? IsPublicAsset { get; set; }

        /// <summary>
        /// <para>The media asset ID. If specified, the system queries based on this ID and verifies whether it is a valid MediaId.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>20b48fb04483915d4f2cd8ac</b></b></para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The project ID, used to filter media assets under a specified project. If both this parameter and ProductionId in BizConfig are specified, ProjectId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pd_123456</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The custom unique identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>md435****36754</para>
        /// </summary>
        [NameInMap("ReferenceId")]
        [Validation(Required=false)]
        public string ReferenceId { get; set; }

    }

}
