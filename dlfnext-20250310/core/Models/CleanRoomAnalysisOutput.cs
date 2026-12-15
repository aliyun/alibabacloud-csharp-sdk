// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomAnalysisOutput : TeaModel {
        /// <summary>
        /// <para>The maximum number of rows allowed for output in a single run. The value must be a positive integer ranging from 1 to 2147483646.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("maxRows")]
        [Validation(Required=false)]
        public long? MaxRows { get; set; }

        /// <summary>
        /// <para>The name of the logical output table, which must match the regular expression [a-z][a-z0-9_]{0,127}. At runtime, a runId suffix is appended, and the data is written directly to the destination Paimon database configured by the workspace creator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>overlap_summary</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The destination output database information frozen when the analysis version is submitted. This information is derived from the outputDestination configuration of the workspace creator and does not need to be specified when submitting an analysis request.</para>
        /// </summary>
        [NameInMap("outputDestination")]
        [Validation(Required=false)]
        public CleanRoomOutputDestination OutputDestination { get; set; }

    }

}
