// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreateSearchLibRequest : TeaModel {
        /// <summary>
        /// <para>The configuration of the search library. The value is a JSON string that contains the following field:</para>
        /// <list type="bullet">
        /// <item><description>faceGroupIds: the IDs of self-registered face libraries. The face libraries are created by calling CreateRecognitionLib. You can specify up to three self-registered face libraries. Separate multiple IDs with commas (,).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;faceGroupIds&quot;:&quot;xxx1,xxx2,xx3&quot;}</para>
        /// </summary>
        [NameInMap("SearchLibConfig")]
        [Validation(Required=false)]
        public string SearchLibConfig { get; set; }

        /// <summary>
        /// <para>The name of the search library. It must be a combination of digits and letters. For IP camera (IPC) scenarios, the prefix must be &quot;IPCamera_&quot;. For other scenarios, you can customize the name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test1</para>
        /// </summary>
        [NameInMap("SearchLibName")]
        [Validation(Required=false)]
        public string SearchLibName { get; set; }

    }

}
