// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomAnalysisParameter : TeaModel {
        /// <summary>
        /// <para>The default value of the parameter. This value is optional, can be up to 4,096 characters in length, and must meet the format requirements of the corresponding data type. If omitted, the parameter must be explicitly provided when running the analysis.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("defaultValue")]
        [Validation(Required=false)]
        public string DefaultValue { get; set; }

        /// <summary>
        /// <para>The parameter name. It must be unique within the same analysis and match the pattern [A-Za-z_][A-Za-z0-9_]{0,63}.</para>
        /// 
        /// <b>Example:</b>
        /// <para>min_count</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The data type of the parameter. Valid values: STRING, INT, BIGINT, DOUBLE, and BOOLEAN.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INT</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
