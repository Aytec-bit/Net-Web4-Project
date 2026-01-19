import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { reservationService, paymentService } from '../services/api';
import './PaymentPage.css';

function PaymentPage() {
  const { reservationId } = useParams();
  const navigate = useNavigate();

  const [reservation, setReservation] = useState(null);
  const [paymentMethod, setPaymentMethod] = useState(0); // 0 = CreditCard
  const [cardNumber, setCardNumber] = useState('');
  const [cardHolderName, setCardHolderName] = useState('');
  const [processing, setProcessing] = useState(false);
  const [error, setError] = useState(null);
  const [timeLeft, setTimeLeft] = useState(null);

  useEffect(() => {
    loadReservation();
  }, [reservationId]);

  useEffect(() => {
    if (!reservation) return;

    const timer = setInterval(() => {
      const now = new Date();
      const expires = new Date(reservation.expiresAt);
      const diff = expires - now;

      if (diff <= 0) {
        setTimeLeft('Expiré');
        clearInterval(timer);
      } else {
        const minutes = Math.floor(diff / 60000);
        const seconds = Math.floor((diff % 60000) / 1000);
        setTimeLeft(`${minutes}:${seconds.toString().padStart(2, '0')}`);
      }
    }, 1000);

    return () => clearInterval(timer);
  }, [reservation]);

  const loadReservation = async () => {
    try {
      const response = await reservationService.getById(reservationId);
      setReservation(response.data);
    } catch (err) {
      setError('Erreur lors du chargement de la réservation');
      console.error(err);
    }
  };

  const handlePayment = async (e) => {
    e.preventDefault();
    setProcessing(true);
    setError(null);

    try {
      const paymentData = {
        reservationId: parseInt(reservationId),
        paymentMethod,
        cardNumber: cardNumber || '1234567890123456', // Fictif
        cardHolderName: cardHolderName || 'Test User',
      };

      const response = await paymentService.process(paymentData);

      if (response.data.success) {
        alert('🎉 Paiement réussi ! Vos billets ont été générés.');
        navigate('/profile');
      } else {
        setError(response.data.message || 'Échec du paiement');
      }
    } catch (err) {
      setError(err.response?.data?.message || 'Erreur lors du paiement');
    } finally {
      setProcessing(false);
    }
  };

  if (!reservation) return <div className="loading">Chargement...</div>;

  return (
    <div className="payment-page">
      <div className="payment-container">
        <div className="payment-header">
          <h1>💳 Paiement</h1>
          {timeLeft && (
            <div className="timer">
              ⏰ Temps restant : <strong>{timeLeft}</strong>
            </div>
          )}
        </div>

        <div className="payment-content">
          <div className="reservation-info">
            <h2>Récapitulatif de la réservation</h2>

            <div className="info-card">
              <p><strong>Événement :</strong> {reservation.eventName}</p>
              <p><strong>Date :</strong> {new Date(reservation.eventDate).toLocaleDateString('fr-FR')}</p>
              <p><strong>Lieu :</strong> {reservation.stadiumName}</p>
              <p><strong>Code de réservation :</strong> {reservation.reservationCode}</p>
            </div>

            <h3>Places réservées</h3>
            <div className="seats-list">
              {reservation.seats.map((seat) => (
                <div key={seat.seatId} className="seat-item">
                  <span>Siège {seat.seatNumber} - Rangée {seat.row}</span>
                  <span>{seat.price}€</span>
                </div>
              ))}
            </div>

            <div className="total-amount">
              <strong>Total à payer :</strong>
              <strong className="amount">{reservation.totalAmount}€</strong>
            </div>
          </div>

          <div className="payment-form-container">
            <h2>Moyen de paiement</h2>

            {error && <div className="error-message">{error}</div>}

            <form onSubmit={handlePayment} className="payment-form">
              <div className="form-group">
                <label>Méthode de paiement</label>
                <select
                  value={paymentMethod}
                  onChange={(e) => setPaymentMethod(parseInt(e.target.value))}
                >
                  <option value={0}>Carte de crédit</option>
                  <option value={1}>Carte de débit</option>
                  <option value={2}>QR Code</option>
                  <option value={3}>Virement bancaire</option>
                </select>
              </div>

              {(paymentMethod === 0 || paymentMethod === 1) && (
                <>
                  <div className="form-group">
                    <label>Numéro de carte (fictif)</label>
                    <input
                      type="text"
                      value={cardNumber}
                      onChange={(e) => setCardNumber(e.target.value)}
                      placeholder="1234 5678 9012 3456"
                      maxLength="19"
                    />
                    <small>Utilisez n'importe quel numéro (paiement fictif)</small>
                  </div>

                  <div className="form-group">
                    <label>Nom sur la carte</label>
                    <input
                      type="text"
                      value={cardHolderName}
                      onChange={(e) => setCardHolderName(e.target.value)}
                      placeholder="Jean Dupont"
                    />
                  </div>
                </>
              )}

              {paymentMethod === 2 && (
                <div className="qr-info">
                  <p>📱 Scanner le QR code pour payer</p>
                  <div className="qr-placeholder">QR Code fictif</div>
                </div>
              )}

              {paymentMethod === 3 && (
                <div className="bank-info">
                  <p><strong>IBAN :</strong> FR76 1234 5678 9012 3456 7890 123</p>
                  <p><strong>BIC :</strong> ABCDFR2AXXX</p>
                  <p><strong>Référence :</strong> {reservation.reservationCode}</p>
                </div>
              )}

              <button
                type="submit"
                disabled={processing}
                className="btn-pay"
              >
                {processing ? 'Traitement...' : `Payer ${reservation.totalAmount}€`}
              </button>

              <p className="payment-note">
                🔒 Paiement sécurisé (simulation)
              </p>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
}

export default PaymentPage;
