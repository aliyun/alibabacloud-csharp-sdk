// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateCrossCloudImportPipelineRunAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The release notes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Publish premium statistics</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the release package.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SIT to UAT</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The HTTP or HTTPS OSS download URL of the release package that can be read by the destination workspace. The URL can contain up to 4,096 characters, including signature parameters. You can also pass a local release package file stream by using the file upload method of the SDK.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/package.zip">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/package.zip</a></para>
        /// </summary>
        [NameInMap("PackageSource")]
        [Validation(Required=false)]
        public Stream PackageSourceObject { get; set; }

        /// <summary>
        /// <para>The ID of the destination workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20000</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
