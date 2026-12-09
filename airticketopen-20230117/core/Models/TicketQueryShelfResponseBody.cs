// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AirticketOpen20230117.Models
{
    public class TicketQueryShelfResponseBody : TeaModel {
        /// <summary>
        /// <para>The data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TicketQueryShelfResponseBodyData Data { get; set; }
        public class TicketQueryShelfResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The shelves.</para>
            /// </summary>
            [NameInMap("Shelves")]
            [Validation(Required=false)]
            public List<TicketQueryShelfResponseBodyDataShelves> Shelves { get; set; }
            public class TicketQueryShelfResponseBodyDataShelves : TeaModel {
                /// <summary>
                /// <para>The shelf ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1951890</para>
                /// </summary>
                [NameInMap("ShelfId")]
                [Validation(Required=false)]
                public long? ShelfId { get; set; }

                /// <summary>
                /// <para>The shelf index.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ShelfIndex")]
                [Validation(Required=false)]
                public int? ShelfIndex { get; set; }

                /// <summary>
                /// <para>The shelf name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1-day ticket</para>
                /// </summary>
                [NameInMap("ShelfName")]
                [Validation(Required=false)]
                public string ShelfName { get; set; }

                /// <summary>
                /// <para>The shelf tabs.</para>
                /// </summary>
                [NameInMap("Tabs")]
                [Validation(Required=false)]
                public List<TicketQueryShelfResponseBodyDataShelvesTabs> Tabs { get; set; }
                public class TicketQueryShelfResponseBodyDataShelvesTabs : TeaModel {
                    /// <summary>
                    /// <para>The shelf cells, which are combinations of SPUs and ticket types.</para>
                    /// </summary>
                    [NameInMap("Cells")]
                    [Validation(Required=false)]
                    public List<TicketQueryShelfResponseBodyDataShelvesTabsCells> Cells { get; set; }
                    public class TicketQueryShelfResponseBodyDataShelvesTabsCells : TeaModel {
                        /// <summary>
                        /// <para>The standard product unit (SPU) ID of the charge item.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3507</para>
                        /// </summary>
                        [NameInMap("SpuId")]
                        [Validation(Required=false)]
                        public long? SpuId { get; set; }

                        /// <summary>
                        /// <para>The ticket type ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>60484007</para>
                        /// </summary>
                        [NameInMap("TicketKindId")]
                        [Validation(Required=false)]
                        public long? TicketKindId { get; set; }

                    }

                    /// <summary>
                    /// <para>The tab index.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("TabIndex")]
                    [Validation(Required=false)]
                    public int? TabIndex { get; set; }

                    /// <summary>
                    /// <para>The tab name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Attraction ticket</para>
                    /// </summary>
                    [NameInMap("TabName")]
                    [Validation(Required=false)]
                    public string TabName { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ScenicIdInvalid</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid ScenicId</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>51593418-8C73-5E47-8BA8-3F1D4A00CC0B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
