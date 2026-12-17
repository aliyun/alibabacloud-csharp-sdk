// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class CreateFpShotDBRequest : TeaModel {
        /// <summary>
        /// <para>The configuration of the fingerprint library. Default value: empty. You can customize the configuration. The value is a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The description of the DNA library.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a text DNA library</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The model ID of the DNA library.</para>
        /// <list type="bullet">
        /// <item><description><para>The model ID for text DNA is <b>11</b> (deprecated).</para>
        /// </description></item>
        /// <item><description><para>The model ID for video DNA is <b>12</b>.</para>
        /// </description></item>
        /// <item><description><para>The model ID for audio DNA is <b>13</b>.</para>
        /// </description></item>
        /// <item><description><para>The model ID for image DNA is <b>14</b> (deprecated).</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public int? ModelId { get; set; }

        /// <summary>
        /// <para>The name of the DNA library.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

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
