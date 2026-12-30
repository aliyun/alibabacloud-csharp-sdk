// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class AddCloudAccessRequest : TeaModel {
        /// <summary>
        /// <para>The cloud service provider. Currently, only Tencent Cloud (<b>Tencent</b>) is supported. Note: This parameter is actually required. If it is not provided, the API returns a MissingParameter (400) error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Tencent</para>
        /// </summary>
        [NameInMap("CloudName")]
        [Validation(Required=false)]
        public string CloudName { get; set; }

        /// <summary>
        /// <para>The secret ID for accessing cloud resource sets. Note: This parameter is actually required. If it is not provided, the API returns a MissingParameter (400) error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SecretId</para>
        /// </summary>
        [NameInMap("SecretId")]
        [Validation(Required=false)]
        public string SecretId { get; set; }

        /// <summary>
        /// <para>The secret of the access key. Valid values:</para>
        /// <ol>
        /// <item><description>If AkType is set to primary:</description></item>
        /// </ol>
        /// <list type="bullet">
        /// <item><description><b>Tencent</b>: the SecretAccessKey of the primary account</description></item>
        /// </list>
        /// <ol start="2">
        /// <item><description>If AkType is set to sub:</description></item>
        /// </ol>
        /// <list type="bullet">
        /// <item><description><b>Tencent</b>: the SecretAccessKey of the sub-account</description></item>
        /// </list>
        /// <para>Note: This parameter is actually required. If it is not provided, the API returns a MissingParameter (400) error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SecretKey</para>
        /// </summary>
        [NameInMap("SecretKey")]
        [Validation(Required=false)]
        public string SecretKey { get; set; }

    }

}
