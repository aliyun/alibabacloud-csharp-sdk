// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class BatchGetMediaInfosRequest : TeaModel {
        /// <summary>
        /// <para>The additional information about the media assets to query. By default, only BasicInfo is returned. Additional file information includes:</para>
        /// <list type="bullet">
        /// <item><description><para>FileInfo</para>
        /// </description></item>
        /// <item><description><para>DynamicMetaData</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FileInfo,DynamicMetaData</para>
        /// </summary>
        [NameInMap("AdditionType")]
        [Validation(Required=false)]
        public string AdditionType { get; set; }

        /// <summary>
        /// <para>The authentication expiration time, in seconds.</para>
        /// <list type="bullet">
        /// <item><description>Minimum value: <b>1</b>.</description></item>
        /// <item><description>Maximum value: 86400.</description></item>
        /// <item><description>Default value: 3600.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("AuthTimeout")]
        [Validation(Required=false)]
        public long? AuthTimeout { get; set; }

        /// <summary>
        /// <para>The IDs of the media assets to query, separated by commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>b48fb04483915d4f2cd8</b></b></b>,<b><b><b>c48fb37407365d4f2cd8</b></b></b></para>
        /// </summary>
        [NameInMap("MediaIds")]
        [Validation(Required=false)]
        public string MediaIds { get; set; }

    }

}
